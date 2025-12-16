using Medhasya.Smriti.Web.Models.Dtos;
using System.Text;
using System.Text.Json;
using MessagePack;

namespace Medhasya.Smriti.Web.Services;

/// <summary>
/// HTTP Client implementation for API communication
/// Handles all REST API calls to the backend with proper error handling and logging
/// Uses MessagePack for binary serialization for improved performance
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiClient> _logger;
    private readonly IConfiguration _configuration;
    private const int MaxRetries = 3;
    private const int InitialDelayMs = 100;
    private const string MessagePackContentType = "application/x-msgpack";
    
    // MessagePack serialization options - use ContractlessStandardResolver to handle classes without [MessagePackObject] attribute
    private static readonly MessagePackSerializerOptions MessagePackOptions = 
        MessagePackSerializerOptions.Standard
            .WithCompression(MessagePackCompression.Lz4BlockArray)
            .WithResolver(MessagePack.Resolvers.ContractlessStandardResolver.Instance);

    // Internal DTO to match API response format
    [MessagePackObject(keyAsPropertyName: true)]
    public class ApiPostDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserProfileImage { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? MediaUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CommentsCount { get; set; }
        public int LikesCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
    }

    // Internal DTO to match API response format for comments
    [MessagePackObject(keyAsPropertyName: true)]
    public class ApiCommentDto
    {
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserProfileImage { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // Internal DTO to match API response format for connections
    [MessagePackObject(keyAsPropertyName: true)]
    public class ApiConnectionDto
    {
        public Guid Id { get; set; }
        public Guid RequesterId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string? RequesterProfileImage { get; set; }
        public Guid ReceiverId { get; set; }
        public string ReceiverName { get; set; } = string.Empty;
        public string? ReceiverProfileImage { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime ConnectedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public ApiClient(HttpClient httpClient, ILogger<ApiClient> logger, IConfiguration configuration)
    {
  _httpClient = httpClient;
        _logger = logger;
     _configuration = configuration;
    }

    /// <summary>
    /// Maps API PostDto to Web PostDto
    /// </summary>
    private static PostDto MapApiPostDtoToWebPostDto(ApiPostDto apiPost)
    {
        return new PostDto
        {
            Id = apiPost.Id,
            UserId = apiPost.UserId,
            Content = apiPost.Content,
            ImageUrl = apiPost.MediaUrl,
            CreatedAt = apiPost.CreatedAt,
            UpdatedAt = apiPost.UpdatedAt,
            LikeCount = apiPost.LikesCount,
            CommentCount = apiPost.CommentsCount,
            IsLikedByUser = apiPost.IsLikedByCurrentUser,
            ShareCount = 0,
            User = string.IsNullOrEmpty(apiPost.UserName) ? null : new UserDto
            {
                Id = apiPost.UserId,
                FirstName = apiPost.UserName.Split(' ')[0],
                LastName = apiPost.UserName.Contains(' ') ? string.Join(" ", apiPost.UserName.Split(' ').Skip(1)) : string.Empty,
                ProfileImageUrl = apiPost.UserProfileImage
            },
            Comments = new List<CommentDto>()
        };
    }

    /// <summary>
    /// Maps API CommentDto to Web CommentDto
    /// </summary>
    private static CommentDto MapApiCommentDtoToWebCommentDto(ApiCommentDto apiComment)
    {
        var nameParts = (apiComment.UserName ?? "Unknown").Split(' ', 2);
        return new CommentDto
        {
            Id = apiComment.Id,
            PostId = apiComment.PostId,
            UserId = apiComment.UserId,
            Content = apiComment.Content,
            CreatedAt = apiComment.CreatedAt,
            UpdatedAt = apiComment.UpdatedAt,
            User = new UserDto
            {
                Id = apiComment.UserId,
                FirstName = nameParts.Length > 0 ? nameParts[0] : "Unknown",
                LastName = nameParts.Length > 1 ? nameParts[1] : "",
                ProfileImageUrl = apiComment.UserProfileImage
            }
        };
    }

    /// <summary>
    /// Maps API ConnectionDto to Web ConnectionDto
    /// </summary>
    private ConnectionDto MapApiConnectionDtoToWebConnectionDto(ApiConnectionDto apiConnection, Guid currentUserId)
    {
        // Determine who is the "other" user (the connected user)
        var isRequester = apiConnection.RequesterId == currentUserId;
        var connectedUserId = isRequester ? apiConnection.ReceiverId : apiConnection.RequesterId;
        var connectedUserName = isRequester ? apiConnection.ReceiverName : apiConnection.RequesterName;
        var connectedUserImage = isRequester ? apiConnection.ReceiverProfileImage : apiConnection.RequesterProfileImage;
        
        var nameParts = connectedUserName.Split(' ', 2);
        
        // Map status: API uses "Accepted", Web expects "Connected"
        var webStatus = apiConnection.Status;
        if (webStatus.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
        {
            webStatus = "Connected";
        }
        
        return new ConnectionDto
        {
            Id = apiConnection.Id,
            UserId = currentUserId,
            ConnectedUserId = connectedUserId,
            Status = webStatus,
            CreatedAt = apiConnection.ConnectedAt,
            ConnectedAt = apiConnection.Status == "Accepted" ? apiConnection.ConnectedAt : null,
            ConnectedUser = new UserDto
            {
                Id = connectedUserId,
                FirstName = nameParts.Length > 0 ? nameParts[0] : "Unknown",
                LastName = nameParts.Length > 1 ? nameParts[1] : "",
                ProfileImageUrl = connectedUserImage
            },
            RequestingUser = new UserDto
            {
                Id = apiConnection.RequesterId,
                FirstName = apiConnection.RequesterName.Split(' ').FirstOrDefault() ?? "Unknown",
                LastName = apiConnection.RequesterName.Split(' ').Skip(1).FirstOrDefault() ?? "",
                ProfileImageUrl = apiConnection.RequesterProfileImage
            }
        };
    }

    #region Helper Methods

    private async Task<T> GetAsync<T>(string endpoint)
    {
        try
        {
            _logger.LogInformation("GET request (MessagePack): {Endpoint}", endpoint);
            
            // Create request with MessagePack Accept header
            var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(MessagePackContentType));
            // Also accept JSON as fallback
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json", 0.9));
            
            var response = await _httpClient.SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("GET failed for {Endpoint}: {StatusCode} - {Error}", endpoint, response.StatusCode, errorContent);
                throw new HttpRequestException($"Request failed: {response.StatusCode}");
            }

            var contentType = response.Content.Headers.ContentType?.MediaType;
            
            // Check if response is MessagePack
            if (contentType == MessagePackContentType || contentType == "application/msgpack")
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogWarning("Empty MessagePack response from {Endpoint}", endpoint);
                    return default(T);
                }
                
                var result = MessagePackSerializer.Deserialize<T>(bytes, MessagePackOptions);
                _logger.LogInformation("GET successful (MessagePack): {Endpoint}", endpoint);
                return result;
            }
            else
            {
                // Fallback to JSON
                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(content))
                {
                    _logger.LogWarning("Empty response from {Endpoint}", endpoint);
                    return default(T);
                }

                var result = JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation("GET successful (JSON fallback): {Endpoint}", endpoint);
                return result;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching {Endpoint}", endpoint);
            throw;
        }
        catch (MessagePackSerializationException ex)
        {
            _logger.LogError(ex, "MessagePack deserialization error for {Endpoint}", endpoint);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error for {Endpoint}", endpoint);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching {Endpoint}", endpoint);
            throw;
        }
    }

    private async Task<T> PostAsync<T>(string endpoint, object data)
    {
        try
        {
            _logger.LogInformation("POST request (MessagePack): {Endpoint}", endpoint);
            
            // Serialize request body with MessagePack
            var msgpackBytes = MessagePackSerializer.Serialize(data, MessagePackOptions);
            var content = new ByteArrayContent(msgpackBytes);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(MessagePackContentType);
            
            // Create request with Accept header for MessagePack
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Content = content;
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(MessagePackContentType));
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json", 0.9));
            
            var response = await _httpClient.SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("POST failed for {Endpoint}: {StatusCode} - {Error}", endpoint, response.StatusCode, errorContent);
                throw new HttpRequestException($"Request failed: {response.StatusCode}");
            }

            var responseContentType = response.Content.Headers.ContentType?.MediaType;
            
            // Check if response is MessagePack
            if (responseContentType == MessagePackContentType || responseContentType == "application/msgpack")
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogWarning("Empty MessagePack response from {Endpoint}", endpoint);
                    return default(T);
                }
                
                var result = MessagePackSerializer.Deserialize<T>(bytes, MessagePackOptions);
                _logger.LogInformation("POST successful (MessagePack): {Endpoint}", endpoint);
                return result;
            }
            else
            {
                // Fallback to JSON
                var responseContent = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(responseContent))
                {
                    _logger.LogWarning("Empty response from {Endpoint}", endpoint);
                    return default(T);
                }

                var result = JsonSerializer.Deserialize<T>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation("POST successful (JSON fallback): {Endpoint}", endpoint);
                return result;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error posting to {Endpoint}", endpoint);
            throw;
        }
        catch (MessagePackSerializationException ex)
        {
            _logger.LogError(ex, "MessagePack serialization error for {Endpoint}", endpoint);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error for {Endpoint}", endpoint);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error posting to {Endpoint}", endpoint);
            throw;
        }
    }

    private async Task<T> PutAsync<T>(string endpoint, object data)
    {
        try
        {
            _logger.LogInformation("PUT request (MessagePack): {Endpoint}", endpoint);
            
            // Serialize request body with MessagePack
            var msgpackBytes = MessagePackSerializer.Serialize(data, MessagePackOptions);
            var content = new ByteArrayContent(msgpackBytes);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(MessagePackContentType);
            
            // Create request with Accept header for MessagePack
            var request = new HttpRequestMessage(HttpMethod.Put, endpoint);
            request.Content = content;
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(MessagePackContentType));
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json", 0.9));
            
            var response = await _httpClient.SendAsync(request);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("PUT failed for {Endpoint}: {StatusCode} - {Error}", endpoint, response.StatusCode, errorContent);
                throw new HttpRequestException($"Request failed: {response.StatusCode}");
            }

            var responseContentType = response.Content.Headers.ContentType?.MediaType;
            
            // Check if response is MessagePack
            if (responseContentType == MessagePackContentType || responseContentType == "application/msgpack")
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogWarning("Empty MessagePack response from {Endpoint}", endpoint);
                    return default(T);
                }
                
                var result = MessagePackSerializer.Deserialize<T>(bytes, MessagePackOptions);
                _logger.LogInformation("PUT successful (MessagePack): {Endpoint}", endpoint);
                return result;
            }
            else
            {
                // Fallback to JSON
                var responseContent = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(responseContent))
                {
                    _logger.LogWarning("Empty response from {Endpoint}", endpoint);
                    return default(T);
                }

                var result = JsonSerializer.Deserialize<T>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                _logger.LogInformation("PUT successful (JSON fallback): {Endpoint}", endpoint);
                return result;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error putting to {Endpoint}", endpoint);
            throw;
        }
        catch (MessagePackSerializationException ex)
        {
            _logger.LogError(ex, "MessagePack serialization error for {Endpoint}", endpoint);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error for {Endpoint}", endpoint);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error putting to {Endpoint}", endpoint);
            throw;
        }
    }

    private async Task DeleteAsync(string endpoint)
    {
        try
        {
            _logger.LogInformation("DELETE request: {Endpoint}", endpoint);
            var response = await _httpClient.DeleteAsync(endpoint);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("DELETE failed for {Endpoint}: {StatusCode} - {Error}", endpoint, response.StatusCode, errorContent);
                throw new HttpRequestException($"Request failed: {response.StatusCode}");
            }

            _logger.LogInformation("DELETE successful: {Endpoint}", endpoint);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error deleting {Endpoint}", endpoint);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting {Endpoint}", endpoint);
            throw;
        }
    }

    #endregion

  #region Posts

    public async Task<IEnumerable<PostDto>> GetFeedAsync(int pageNumber = 1, int pageSize = 20, Guid? userId = null)
    {
        if (userId == null || userId == Guid.Empty)
        {
            throw new ArgumentException("UserId is required to fetch feed", nameof(userId));
        }
        var endpoint = $"/api/posts/feed/{userId}?pageNumber={pageNumber}&pageSize={pageSize}";
        var result = await GetAsync<IEnumerable<ApiPostDto>>(endpoint);
        
        if (result == null)
        {
            return new List<PostDto>();
        }
        
        return result.Select(MapApiPostDtoToWebPostDto).ToList();
    }

    public async Task<PostDto> GetPostAsync(Guid postId)
    {
        var endpoint = $"/api/posts/{postId}";
        var apiPost = await GetAsync<ApiPostDto>(endpoint);
        return apiPost != null ? MapApiPostDtoToWebPostDto(apiPost) : new PostDto();
    }

    public async Task<PostDto> CreatePostAsync(string content, Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("UserId is required to create a post", nameof(userId));
        }
        
        // Process content to convert URLs to clickable links
        var processedContent = ProcessContentForDisplay(content);
        
        var endpoint = $"/api/posts?userId={userId}";
        var data = new { content = processedContent };
        var postId = await PostAsync<Guid>(endpoint, data);
        
        if (postId == Guid.Empty)
        {
            return new PostDto();
        }
        
        // Fetch the created post details
        return await GetPostAsync(postId);
    }

    public async Task<PostDto> CreatePostWithImageAsync(string content, Guid userId, Stream imageStream, string fileName)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("UserId is required to create a post", nameof(userId));
        }

        try
        {
            _logger.LogInformation("Creating post with image for user {UserId}", userId);
            
            using var formData = new MultipartFormDataContent();
            
            // Add content
            var processedContent = ProcessContentForDisplay(content);
            formData.Add(new StringContent(processedContent), "content");
            
            // Add image
            var streamContent = new StreamContent(imageStream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetMimeType(fileName));
            formData.Add(streamContent, "image", fileName);
            
            var endpoint = $"/api/posts/with-image?userId={userId}";
            var response = await _httpClient.PostAsync(endpoint, formData);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("POST with image failed: {StatusCode} - {Error}", response.StatusCode, errorContent);
                throw new HttpRequestException($"Request failed: {response.StatusCode}");
            }
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var postId = JsonSerializer.Deserialize<Guid>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            if (postId == Guid.Empty)
            {
                return new PostDto();
            }
            
            return await GetPostAsync(postId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating post with image");
            throw;
        }
    }

    public async Task<PostDto> CreatePostWithMediaUrlAsync(string content, Guid userId, string mediaUrl)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("UserId is required to create a post", nameof(userId));
        }

        try
        {
            _logger.LogInformation("Creating post with media URL for user {UserId}, MediaUrl: {MediaUrl}", userId, mediaUrl);
            
            var endpoint = $"/api/posts?userId={userId}";
            // Use PascalCase property names to match C# CreatePostCommand
            var data = new { Content = content, MediaUrl = mediaUrl };
            
            _logger.LogInformation("Sending POST request to {Endpoint} with data: Content={Content}, MediaUrl={MediaUrl}", 
                endpoint, content, mediaUrl);
            
            var postId = await PostAsync<Guid>(endpoint, data);
            
            _logger.LogInformation("Post created with ID: {PostId}", postId);
            
            if (postId == Guid.Empty)
            {
                return new PostDto();
            }
            
            return await GetPostAsync(postId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating post with media URL");
            throw;
        }
    }

    /// <summary>
    /// Process content to convert URLs to clickable links and handle image placeholders
    /// </summary>
    private static string ProcessContentForDisplay(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        // Remove image placeholders first (they should be handled separately via ImageUrl)
        // Match both ?? and other image placeholder patterns
        content = System.Text.RegularExpressions.Regex.Replace(content, @"\?\?\s*\[Image:[^\]]+\]", "");
        content = System.Text.RegularExpressions.Regex.Replace(content, @"\[Image:[^\]]+\]", "");

        // HTML encode to prevent XSS, but preserve our safe HTML
        content = System.Net.WebUtility.HtmlEncode(content);

        // Convert URLs to clickable links - AFTER encoding so we can safely insert HTML
        var urlPattern = @"https?://[^\s&lt;&gt;\)]+";
        content = System.Text.RegularExpressions.Regex.Replace(content, urlPattern,
            m => $"<a href=\"{System.Net.WebUtility.HtmlEncode(m.Value)}\" target=\"_blank\" rel=\"noopener noreferrer\" class=\"post-link\">{System.Net.WebUtility.HtmlEncode(m.Value)}</a>");

        // Convert newlines to <br> for HTML display
        content = content.Replace("\n", "<br/>");

        return content.Trim();
    }

    private static string GetMimeType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            _ => "application/octet-stream"
        };
    }

    public async Task<PostDto> UpdatePostAsync(Guid postId, string content)
    {
        var endpoint = $"/api/posts/{postId}";
        var processedContent = ProcessContentForDisplay(content);
        var data = new { content = processedContent };
        var apiPost = await PutAsync<ApiPostDto>(endpoint, data);
        return apiPost != null ? MapApiPostDtoToWebPostDto(apiPost) : new PostDto();
    }

    public async Task DeletePostAsync(Guid postId)
    {
        var endpoint = $"/api/posts/{postId}";
        await DeleteAsync(endpoint);
    }

    #endregion

    #region Likes

    public async Task<Guid> LikePostAsync(Guid postId, Guid userId)
    {
        var endpoint = $"/api/posts/{postId}/like?userId={userId}";
        _logger.LogInformation("Liking post at endpoint: {Endpoint}", endpoint);
        await PostAsync<object>(endpoint, new { });
        return postId;
    }

    public async Task UnlikePostAsync(Guid postId, Guid userId)
    {
        var endpoint = $"/api/posts/{postId}/like?userId={userId}";
        _logger.LogInformation("Unliking post at endpoint: {Endpoint}", endpoint);
        await DeleteAsync(endpoint);
    }

    public async Task<int> GetPostLikeCountAsync(Guid postId)
    {
        var endpoint = $"/api/posts/{postId}/likes/count";
        _logger.LogInformation("Getting like count at endpoint: {Endpoint}", endpoint);
        return await GetAsync<int>(endpoint);
    }

    public async Task<bool> IsPostLikedByUserAsync(Guid postId, Guid userId)
    {
        var endpoint = $"/api/posts/{postId}/likes/is-liked?userId={userId}";
        _logger.LogInformation("Checking if liked at endpoint: {Endpoint}", endpoint);
        return await GetAsync<bool>(endpoint);
    }

    public async Task<IEnumerable<UserDto>> GetPostLikesAsync(Guid postId)
    {
        var endpoint = $"/api/posts/{postId}/likes";
        _logger.LogInformation("Getting likes at endpoint: {Endpoint}", endpoint);
        var result = await GetAsync<IEnumerable<UserDto>>(endpoint);
        return result ?? new List<UserDto>();
    }

    #endregion

    #region Comments

    public async Task<IEnumerable<CommentDto>> GetPostCommentsAsync(Guid postId)
    {
        var endpoint = $"/api/comments/post/{postId}";
        _logger.LogInformation("Fetching comments from: {Endpoint}", endpoint);
        var result = await GetAsync<IEnumerable<ApiCommentDto>>(endpoint);
        
        if (result == null)
        {
            return new List<CommentDto>();
        }
        
        return result.Select(MapApiCommentDtoToWebCommentDto).ToList();
    }

    public async Task<CommentDto> GetCommentAsync(Guid commentId)
    {
        var endpoint = $"/api/comments/{commentId}";
        var apiComment = await GetAsync<ApiCommentDto>(endpoint);
        return apiComment != null ? MapApiCommentDtoToWebCommentDto(apiComment) : new CommentDto();
    }

    public async Task<CommentDto> CreateCommentAsync(Guid postId, string content, Guid userId)
    {
        // API endpoint: POST /api/comments/post/{postId}?userId={userId}
        var endpoint = $"/api/comments/post/{postId}?userId={userId}";
        var data = new { Content = content };
        
        _logger.LogInformation("Creating comment at endpoint: {Endpoint}", endpoint);
        
        // The API returns a Guid (the comment ID), then we need to fetch the full comment
        var commentId = await PostAsync<Guid>(endpoint, data);
        
        // Fetch the created comment to return full details
        var comment = await GetCommentAsync(commentId);
        return comment;
    }

    public async Task<CommentDto> UpdateCommentAsync(Guid commentId, string content)
    {
        var endpoint = $"/api/comments/{commentId}";
        var data = new { content };
        return await PutAsync<CommentDto>(endpoint, data);
    }

    public async Task DeleteCommentAsync(Guid commentId)
    {
        var endpoint = $"/api/comments/{commentId}";
        await DeleteAsync(endpoint);
    }

    #endregion

    #region Users

    public async Task<UserDto> GetCurrentUserAsync()
    {
        // This method cannot work without a userId - the API requires authentication or userId
        // Return null and let calling code use GetUserAsync(userId) instead
        _logger.LogWarning("GetCurrentUserAsync called without userId - returning null. Use GetUserAsync(userId) instead.");
        return null;
    }

    public async Task<UserDto> GetUserAsync(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            _logger.LogWarning("GetUserAsync: userId is empty");
            return null;
        }
        
        try
        {
            var endpoint = $"/api/users/{userId}";
            _logger.LogInformation("Getting user from: {Endpoint}", endpoint);
            return await GetAsync<UserDto>(endpoint);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "GetUserAsync failed for userId: {UserId}", userId);
            return null;
        }
    }

    public async Task<UserDto> UpdateUserAsync(UserDto user)
    {
        var endpoint = $"/api/users/{user.Id}";
        return await PutAsync<UserDto>(endpoint, user);
    }

    public async Task<IEnumerable<UserDto>> SearchUsersAsync(string query, int pageNumber = 1, int pageSize = 20)
    {
        var endpoint = $"/api/users/search?query={Uri.EscapeDataString(query)}&pageNumber={pageNumber}&pageSize={pageSize}";
        var result = await GetAsync<IEnumerable<UserDto>>(endpoint);
        return result ?? new List<UserDto>();
    }

    #endregion

    #region Connections

    public async Task<IEnumerable<ConnectionDto>> GetUserConnectionsAsync(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            _logger.LogWarning("GetUserConnectionsAsync: userId is empty");
            return new List<ConnectionDto>();
        }
        
        // Correct endpoint is /api/connections/user/{userId}
        var endpoint = $"/api/connections/user/{userId}";
        _logger.LogInformation("Getting connections for user {UserId} from {Endpoint}", userId, endpoint);
        
        try
        {
            var apiConnections = await GetAsync<IEnumerable<ApiConnectionDto>>(endpoint);
            
            if (apiConnections == null || !apiConnections.Any())
            {
                _logger.LogInformation("No connections found for user {UserId}", userId);
                return new List<ConnectionDto>();
            }
            
            var webConnections = apiConnections.Select(c => MapApiConnectionDtoToWebConnectionDto(c, userId)).ToList();
            _logger.LogInformation("Got {Count} connections for user {UserId}", webConnections.Count, userId);
            return webConnections;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error getting connections for user {UserId}", userId);
            return new List<ConnectionDto>();
        }
    }

    public async Task<IEnumerable<ConnectionDto>> GetConnectionsAsync(Guid userId)
    {
        return await GetUserConnectionsAsync(userId);
    }

    public async Task<IEnumerable<ConnectionDto>> GetPendingRequestsAsync()
    {
        // This method cannot get pending requests without a userId
        // Use GetPendingConnectionsAsync(userId) instead
        _logger.LogWarning("GetPendingRequestsAsync called without userId - returning empty list. Use GetPendingConnectionsAsync(userId) instead.");
        return new List<ConnectionDto>();
    }

    public async Task<IEnumerable<ConnectionDto>> GetPendingConnectionsAsync(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            _logger.LogWarning("GetPendingConnectionsAsync: userId is empty");
            return new List<ConnectionDto>();
        }
        
        // Correct endpoint is /api/connections/{userId}/pending-requests
        var endpoint = $"/api/connections/{userId}/pending-requests";
        _logger.LogInformation("Getting pending connections from {Endpoint}", endpoint);
        
        try
        {
            var apiConnections = await GetAsync<IEnumerable<ApiConnectionDto>>(endpoint);
            
            if (apiConnections == null || !apiConnections.Any())
            {
                return new List<ConnectionDto>();
            }
            
            return apiConnections.Select(c => MapApiConnectionDtoToWebConnectionDto(c, userId)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error getting pending connections for user {UserId}", userId);
            return new List<ConnectionDto>();
        }
    }

    public async Task<IEnumerable<UserDto>> GetConnectionSuggestionsAsync(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            _logger.LogWarning("GetConnectionSuggestionsAsync: userId is empty");
            return new List<UserDto>();
        }
        
        try
        {
            // Correct endpoint is /api/connections/{userId}/recommendations
            var endpoint = $"/api/connections/{userId}/recommendations";
            var result = await GetAsync<IEnumerable<UserDto>>(endpoint);
            return result ?? new List<UserDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error getting connection suggestions for user {UserId}", userId);
            return new List<UserDto>();
        }
    }

    public async Task<IEnumerable<UserDto>> GetRecommendedConnectionsAsync()
    {
        // This method cannot get recommendations without a userId
        // Use GetConnectionSuggestionsAsync(userId) instead
        _logger.LogWarning("GetRecommendedConnectionsAsync called without userId - returning empty list. Use GetConnectionSuggestionsAsync(userId) instead.");
        return new List<UserDto>();
    }

    public async Task<string> CheckConnectionStatusAsync(Guid targetUserId)
    {
        var endpoint = $"/api/connections/status/{targetUserId}";
        return await GetAsync<string>(endpoint) ?? "none";
    }

    public async Task SendConnectionRequestAsync(Guid targetUserId, Guid? requesterId = null)
    {
        // API expects: POST /api/connections/request/{receiverId}?requesterId={userId}
        var endpoint = $"/api/connections/request/{targetUserId}";
        
        if (requesterId.HasValue && requesterId.Value != Guid.Empty)
        {
            endpoint += $"?requesterId={requesterId.Value}";
        }
        
        _logger.LogInformation("Sending connection request to: {Endpoint}", endpoint);
        
        try
        {
            var response = await _httpClient.PostAsync(endpoint, new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            
            _logger.LogInformation("Connection request response: {StatusCode}", response.StatusCode);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Connection request failed: {StatusCode} - {Error}", response.StatusCode, errorContent);
                throw new HttpRequestException($"Connection request failed: {response.StatusCode} - {errorContent}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending connection request to {UserId}", targetUserId);
            throw;
        }
    }

    public async Task AcceptConnectionRequestAsync(Guid connectionId)
    {
        var endpoint = $"/api/connections/{connectionId}/accept";
        await PostAsync<object>(endpoint, new { });
    }

    public async Task DeclineConnectionRequestAsync(Guid connectionId)
    {
        var endpoint = $"/api/connections/{connectionId}/decline";
        await PostAsync<object>(endpoint, new { });
    }

    public async Task RemoveConnectionAsync(Guid connectionId)
    {
        var endpoint = $"/api/connections/{connectionId}";
        await DeleteAsync(endpoint);
    }

    #endregion

    #region Follows

    public async Task FollowUserAsync(Guid userId)
    {
        var endpoint = $"/api/follows/{userId}";
        await PostAsync<object>(endpoint, new { });
    }

    public async Task UnfollowUserAsync(Guid userId)
    {
        var endpoint = $"/api/follows/{userId}";
        await DeleteAsync(endpoint);
    }

    public async Task<IEnumerable<UserDto>> GetFollowersAsync(Guid userId)
    {
        var endpoint = $"/api/follows/{userId}/followers";
        var result = await GetAsync<IEnumerable<UserDto>>(endpoint);
        return result ?? new List<UserDto>();
    }

    public async Task<IEnumerable<UserDto>> GetFollowingAsync(Guid userId)
    {
        var endpoint = $"/api/follows/{userId}/following";
        var result = await GetAsync<IEnumerable<UserDto>>(endpoint);
        return result ?? new List<UserDto>();
    }

    public async Task<bool> IsFollowingAsync(Guid userId)
    {
        var endpoint = $"/api/follows/{userId}/is-following";
        return await GetAsync<bool>(endpoint);
    }

    public async Task<(int followers, int following)> GetFollowCountsAsync(Guid userId)
    {
        var endpoint = $"/api/follows/{userId}/counts";
        var result = await GetAsync<dynamic>(endpoint);
        return (0, 0);
    }

    #endregion

    #region Notifications

    public async Task<IEnumerable<NotificationDto>> GetNotificationsAsync(int pageNumber = 1, int pageSize = 20)
    {
        var endpoint = $"/api/notifications?pageNumber={pageNumber}&pageSize={pageSize}";
        var result = await GetAsync<IEnumerable<NotificationDto>>(endpoint);
        return result ?? new List<NotificationDto>();
    }

    public async Task<int> GetUnreadCountAsync()
    {
        var endpoint = "/api/notifications/unread-count";
        return await GetAsync<int>(endpoint);
    }

    public async Task MarkAsReadAsync(Guid notificationId)
    {
        var endpoint = $"/api/notifications/{notificationId}/mark-as-read";
        await PostAsync<object>(endpoint, new { });
    }

    public async Task MarkAllAsReadAsync()
    {
        var endpoint = "/api/notifications/mark-all-as-read";
        await PostAsync<object>(endpoint, new { });
    }

    public async Task DeleteNotificationAsync(Guid notificationId)
    {
        var endpoint = $"/api/notifications/{notificationId}";
        await DeleteAsync(endpoint);
    }

    #endregion

    #region Search

    public async Task<SearchResultsDto> SearchAsync(string query, string[] filters = null, int pageNumber = 1, int pageSize = 20)
    {
        try
        {
            _logger.LogInformation("Searching for: {Query}", query);
            
            // Search posts first
            List<PostDto> posts = new();
            try
            {
                // Try advanced search endpoint
                var postsEndpoint = "/api/search/posts";
                var postsFilter = new 
                { 
                    searchTerm = query,
                    page = pageNumber,
                    pageSize = pageSize,
                    sortBy = "relevance"
                };
                
                var postsResult = await PostAsync<SearchResultWrapperInternal>(postsEndpoint, postsFilter);
                if (postsResult?.Items != null)
                {
                    // Map to PostDto - the Items here would be post search results
                    // For now, return empty as the advanced search returns different DTOs
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Advanced post search failed, trying fallback");
            }
            
            // Fallback: Use post repository search
            if (!posts.Any())
            {
                try
                {
                    var endpoint = $"/api/posts?search={Uri.EscapeDataString(query)}&pageNumber={pageNumber}&pageSize={pageSize}";
                    var apiPosts = await GetAsync<IEnumerable<ApiPostDto>>(endpoint);
                    if (apiPosts != null)
                    {
                        posts = apiPosts.Select(MapApiPostDtoToWebPostDto).ToList();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Post search fallback also failed");
                }
            }

            // Search users using existing SearchUsersAsync
            List<UserDto> users = new();
            try
            {
                var userResults = await SearchUsersAsync(query, pageNumber, pageSize);
                users = userResults.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error searching users");
            }

            return new SearchResultsDto
            {
                Posts = posts,
                Users = users,
                TotalPostsCount = posts.Count,
                TotalUsersCount = users.Count,
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during search");
            return new SearchResultsDto
            {
                Posts = new List<PostDto>(),
                Users = new List<UserDto>(),
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }
    }

    // Internal wrapper class for search results
    private class SearchResultWrapperInternal
    {
        public IEnumerable<object> Items { get; set; } = new List<object>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public async Task<IEnumerable<string>> GetTrendingTopicsAsync()
    {
        try
        {
            var endpoint = "/api/search/trending";
            var result = await GetAsync<IEnumerable<TrendingDtoInternal>>(endpoint);
            return result?.Select(t => t.Term) ?? new List<string>();
        }
        catch
        {
            // Return mock data if API fails
            return new List<string> { "Technology", "Career", "Innovation", "Leadership", "Growth" };
        }
    }

    // Internal DTO for trending
    private class TrendingDtoInternal
    {
        public string Term { get; set; } = string.Empty;
        public int SearchCount { get; set; }
    }

    public async Task<IEnumerable<string>> GetTrendingHashtagsAsync()
    {
        try
        {
            var endpoint = "/api/search/trending";
            var result = await GetAsync<IEnumerable<TrendingDtoInternal>>(endpoint);
            return result?.Select(t => t.Term) ?? new List<string>();
        }
        catch
        {
            // Return mock data if API fails
            return new List<string> { "Technology", "Career", "Innovation", "Leadership", "Growth" };
        }
    }

    #endregion

    #region Health

    public async Task<bool> HealthCheckAsync()
    {
        try
        {
            _logger.LogInformation("Performing health check");
            var endpoint = "/health";
            var response = await _httpClient.GetAsync(endpoint);
            var isHealthy = response.IsSuccessStatusCode;
            _logger.LogInformation("Health check result: {IsHealthy}", isHealthy);
            return isHealthy;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return false;
        }
    }

    #endregion
}
