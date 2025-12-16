using MediatR;
using Medhasya.Smriti.Application.Notifications.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Notifications.Queries;

public class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, IReadOnlyList<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;

    public GetUserNotificationsQueryHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<IReadOnlyList<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _notificationRepository.GetUserNotificationsAsync(
     request.UserId,
            request.UnreadOnly,
       request.Page,
            request.PageSize);

  return notifications.Select(n => new NotificationDto
        {
       Id = n.Id,
         UserId = n.ReceiverId,
   Type = n.Type,
  Title = n.Title,
            Message = n.Message,
     Data = n.Data,
        RelatedEntityId = n.RelatedEntityId,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt,
            ReadAt = n.ReadAt
 }).ToList().AsReadOnly();
    }
}
