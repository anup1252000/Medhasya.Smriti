using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class Connection
{
  [Key(0)]
  public Guid Id { get; set; }
  [Key(1)]
  public Guid RequesterId { get; set; }
  [Key(2)]
  public Guid ReceiverId { get; set; }
  [Key(3)]
  public ConnectionStatus Status { get; set; }
  [Key(4)]
  public DateTime CreatedAt { get; set; }
  [Key(5)]
  public DateTime? UpdatedAt { get; set; }
  [Key(6)]
  public User Requester { get; set; } = null!;
  [Key(7)]
  public User Receiver { get; set; } = null!;
}

public enum ConnectionStatus
{
  Pending,
  Accepted,
  Declined
}