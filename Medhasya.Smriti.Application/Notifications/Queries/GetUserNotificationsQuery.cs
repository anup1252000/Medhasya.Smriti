using MediatR;
using Medhasya.Smriti.Application.Notifications.Models;

namespace Medhasya.Smriti.Application.Notifications.Queries;

public class GetUserNotificationsQuery : IRequest<IReadOnlyList<NotificationDto>>
{
    public Guid UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
   public bool UnreadOnly { get; set; } = false;
}
