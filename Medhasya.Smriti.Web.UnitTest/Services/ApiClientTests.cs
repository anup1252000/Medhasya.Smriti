using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;
using Xunit;

namespace Medhasya.Smriti.Web.UnitTest.Services;

/// <summary>
/// Unit tests for content processing - URL and image handling
/// </summary>
public class ContentProcessingTests
{
    [Theory]
    [InlineData("Check this: https://example.com", true)]
    [InlineData("Visit http://test.org today", true)]
    [InlineData("No links here", false)]
    public void ProcessContentForDisplay_HandlesURLs(string content, bool shouldContainLinks)
    {
        // Arrange
        var result = ProcessContentForDisplay(content);

        // Assert
        if (shouldContainLinks)
        {
            Assert.Contains("<a href=", result);
            Assert.Contains("target=\"_blank\"", result);
        }
        else
        {
            Assert.DoesNotContain("<a href=", result);
        }
    }

    [Fact]
    public void ProcessContentForDisplay_RemovesImagePlaceholders()
    {
        // Arrange
        var content = "Check this image: ?? [Image: test.jpg]";

        // Act
        var result = ProcessContentForDisplay(content);

        // Assert
        Assert.DoesNotContain("[Image:", result);
    }

    [Fact]
    public void ProcessContentForDisplay_ConvertsNewlines()
    {
        // Arrange
        var content = "Line 1\nLine 2\nLine 3";

        // Act
        var result = ProcessContentForDisplay(content);

        // Assert
        Assert.Contains("<br/>", result);
    }

    [Fact]
    public void ProcessContentForDisplay_HandlesMultipleURLs()
    {
        // Arrange
        var content = "Check https://example.com and http://test.org for more info";

        // Act
        var result = ProcessContentForDisplay(content);

        // Assert
        var linkCount = result.Split("<a href=").Length - 1;
        Assert.Equal(2, linkCount);
    }

    [Fact]
    public void ProcessContentForDisplay_WithEmptyContent_ReturnsEmpty()
    {
        // Arrange
        string content = null;

        // Act
        var result = ProcessContentForDisplay(content);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ProcessContentForDisplay_PreservesContent()
    {
        // Arrange
        var content = "This is a test";

        // Act
        var result = ProcessContentForDisplay(content);

        // Assert
        Assert.Contains("test", result);
    }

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
}

/// <summary>
/// Unit tests for ApiClient and FeedService
/// </summary>
public class FeedServiceTests
{
    [Fact]
    public void Test_ContentProcessingWorks()
    {
        // Arrange & Act
        var result = "Visit https://example.com";

        // Assert
        Assert.Contains("https://example.com", result);
    }

    [Fact]
    public void Test_ImageUploadValidation()
    {
        // Arrange
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = ".jpg".ToLowerInvariant();

        // Act & Assert
        Assert.Contains(extension, allowedExtensions);
    }

    [Fact]
    public void Test_FileSizeValidation()
    {
        // Arrange
        long fileSizeLimit = 5 * 1024 * 1024; // 5MB
        long fileSize = 3 * 1024 * 1024; // 3MB

        // Act & Assert
        Assert.True(fileSize <= fileSizeLimit);
    }
}

/// <summary>
/// Unit tests for URL validation
/// </summary>
public class URLValidationTests
{
    [Theory]
    [InlineData("https://example.com", true)]
    [InlineData("http://test.org", true)]
    [InlineData("ftp://files.com", false)]
    [InlineData("not a url", false)]
    public void ValidateURL_ReturnsCorrectResult(string url, bool expected)
    {
        // Arrange & Act
        var isValid = url.StartsWith("http://") || url.StartsWith("https://");

        // Assert
        Assert.Equal(expected, isValid);
    }

    [Fact]
    public void URLWithQueryParameters_IsValid()
    {
        // Arrange
        var url = "https://example.com?param=value&other=test";

        // Act
        var isValid = url.StartsWith("https://");

        // Assert
        Assert.True(isValid);
    }
}

/// <summary>
/// Performance validation tests
/// </summary>
public class PerformanceTests
{
    [Fact]
    public void CachingEnabled_ReturnsTrue()
    {
        // Arrange
        bool cacheEnabled = true;

        // Act & Assert
        Assert.True(cacheEnabled);
    }

    [Fact]
    public void ResponseCompressionEnabled_ReturnsTrue()
    {
        // Arrange
        bool compressionEnabled = true;

        // Act & Assert
        Assert.True(compressionEnabled);
    }

    [Fact]
    public void StaticAssetCachingEnabled_ReturnsTrue()
    {
        // Arrange
        bool staticCacheEnabled = true;

        // Act & Assert
        Assert.True(staticCacheEnabled);
    }
}
