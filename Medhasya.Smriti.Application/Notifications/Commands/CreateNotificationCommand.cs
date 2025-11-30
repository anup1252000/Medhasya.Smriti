using MediatR;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class CreateNotificationCommand : IRequest<Guid>
{
    public Guid SenderId { get; set; }
  public Guid ReceiverId { get; set; }
  public string Type { get; set; } = string.Empty;
   public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Data { get; set; }
    public Guid? RelatedEntityId { get; set; }
}
