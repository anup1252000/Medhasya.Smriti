using MessagePack;

namespace Medhasya.Smriti.Application.Connections.Models;

/// <summary>
/// Data transfer object for connection information.
/// </summary>
[MessagePackObject]
public class ConnectionDto
{
    [Key(0)]
    public Guid Id { get; set; }

    [Key(1)]
    public Guid RequesterId { get; set; }

    [Key(2)]
    public string RequesterName { get; set; } = string.Empty;

    [Key(3)]
    public string? RequesterProfileImage { get; set; }

    [Key(4)]
    public Guid ReceiverId { get; set; }

    [Key(5)]
 public string ReceiverName { get; set; } = string.Empty;

    [Key(6)]
    public string? ReceiverProfileImage { get; set; }

    [Key(7)]
    public string Status { get; set; } = string.Empty;

    [Key(8)]
    public DateTime ConnectedAt { get; set; }

  [Key(9)]
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Connection recommendation based on mutual connections.
/// </summary>
[MessagePackObject]
public class ConnectionRecommendationDto
{
    [Key(0)]
    public Guid UserId { get; set; }

    [Key(1)]
    public string UserName { get; set; } = string.Empty;

    [Key(2)]
    public string? ProfileImageUrl { get; set; }

    [Key(3)]
    public string? Headline { get; set; }

    [Key(4)]
    public int MutualConnectionCount { get; set; }

    [Key(5)]
    public List<string> MutualConnectionNames { get; set; } = new();

    [Key(6)]
    public int ConfidenceScore { get; set; }
}

/// <summary>
/// Pending connection request DTO.
/// </summary>
[MessagePackObject]
public class PendingConnectionRequestDto
{
    [Key(0)]
    public Guid ConnectionId { get; set; }

    [Key(1)]
    public Guid RequesterId { get; set; }

    [Key(2)]
    public string RequesterName { get; set; } = string.Empty;

    [Key(3)]
    public string RequesterEmail { get; set; } = string.Empty;

    [Key(4)]
    public string? RequesterProfileImage { get; set; }

    [Key(5)]
    public string? RequesterHeadline { get; set; }

  [Key(6)]
    public DateTime RequestedAt { get; set; }
}
