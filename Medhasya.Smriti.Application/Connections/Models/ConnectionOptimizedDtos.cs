using MessagePack;

namespace Medhasya.Smriti.Application.Connections.Models;

/// <summary>
/// OPTIMIZATION: Lightweight DTO for connection lists.
/// Only includes required fields (30-40% smaller than full entity).
/// Used for connection preview lists and feeds.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class ConnectionPreviewDto
{
    public Guid Id { get; set; }
    public Guid RequesterId { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string? RequesterProfileImage { get; set; }
    public Guid ReceiverId { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public string? ReceiverProfileImage { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// OPTIMIZATION: Compact DTO for connection status checks.
/// Minimal data for status-only queries (50-60% smaller).
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class ConnectionStatusDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// OPTIMIZATION: DTO for pending request summaries.
/// Optimized for feed/list displays.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class PendingRequestSummaryDto
{
    public Guid ConnectionId { get; set; }
    public Guid RequesterId { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string? RequesterProfileImage { get; set; }
    public DateTime RequestedAt { get; set; }
}
