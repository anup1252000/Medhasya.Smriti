namespace Medhasya.Smriti.Domain.Entities;

public class Connection
{
    public Guid Id { get; set; }
    public Guid RequesterId { get; set; }
    public Guid ReceiverId { get; set; }
    public ConnectionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public User Requester { get; set; } = null!;
    public User Receiver { get; set; } = null!;
}

public enum ConnectionStatus
{
    Pending,
    Accepted,
    Declined
}