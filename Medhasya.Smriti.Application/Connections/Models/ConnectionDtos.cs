using MessagePack;

namespace Medhasya.Smriti.Application.Connections.Models;

/// <summary>
/// Data transfer object for connection information.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class ConnectionDto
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

/// <summary>
/// Connection recommendation based on mutual connections.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class ConnectionRecommendationDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public string? Headline { get; set; }
    public int MutualConnectionCount { get; set; }
    public List<string> MutualConnectionNames { get; set; } = new();
    public int ConfidenceScore { get; set; }
}

/// <summary>
/// Pending connection request DTO.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class PendingConnectionRequestDto
{
    public Guid ConnectionId { get; set; }
    public Guid RequesterId { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string RequesterEmail { get; set; } = string.Empty;
    public string? RequesterProfileImage { get; set; }
    public string? RequesterHeadline { get; set; }
    public DateTime RequestedAt { get; set; }
}
