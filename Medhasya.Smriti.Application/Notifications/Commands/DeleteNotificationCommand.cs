using MediatR;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class DeleteNotificationCommand : IRequest<Unit>
{
    public Guid NotificationId { get; set; }
   public Guid UserId { get; set; }
}
