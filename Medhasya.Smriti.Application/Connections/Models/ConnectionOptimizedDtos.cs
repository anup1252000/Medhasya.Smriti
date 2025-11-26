using MessagePack;

namespace Medhasya.Smriti.Application.Connections.Models;

/// <summary>
/// OPTIMIZATION: Lightweight DTO for connection lists.
/// Only includes required fields (30-40% smaller than full entity).
/// Used for connection preview lists and feeds.
/// </summary>
[MessagePackObject]
public class ConnectionPreviewDto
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
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// OPTIMIZATION: Compact DTO for connection status checks.
/// Minimal data for status-only queries (50-60% smaller).
/// </summary>
[MessagePackObject]
public class ConnectionStatusDto
{
    [Key(0)]
    public Guid Id { get; set; }

    [Key(1)]
    public string Status { get; set; } = string.Empty;

    [Key(2)]
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// OPTIMIZATION: DTO for pending request summaries.
/// Optimized for feed/list displays.
/// </summary>
[MessagePackObject]
public class PendingRequestSummaryDto
{
    [Key(0)]
    public Guid ConnectionId { get; set; }

    [Key(1)]
    public Guid RequesterId { get; set; }

    [Key(2)]
    public string RequesterName { get; set; } = string.Empty;

    [Key(3)]
    public string? RequesterProfileImage { get; set; }

    [Key(4)]
    public DateTime RequestedAt { get; set; }
}
