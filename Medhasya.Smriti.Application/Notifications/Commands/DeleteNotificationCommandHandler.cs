using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, Unit>
{
    private readonly INotificationRepository _notificationRepository;

    public DeleteNotificationCommandHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<Unit> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notificationRepository.GetByIdAsync(request.NotificationId)
            ?? throw new KeyNotFoundException($"Notification {request.NotificationId} not found");

        if (notification.ReceiverId != request.UserId)
            throw new UnauthorizedAccessException("You cannot delete another user's notification");

        await _notificationRepository.DeleteAsync(notification);
        return Unit.Value;
    }
}
