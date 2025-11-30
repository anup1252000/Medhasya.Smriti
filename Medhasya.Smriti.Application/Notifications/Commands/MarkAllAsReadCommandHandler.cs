using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class MarkAllAsReadCommandHandler : IRequestHandler<MarkAllAsReadCommand, Unit>
{
    private readonly INotificationRepository _notificationRepository;

    public MarkAllAsReadCommandHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<Unit> Handle(MarkAllAsReadCommand request, CancellationToken cancellationToken)
    {
        await _notificationRepository.MarkAllAsReadAsync(request.UserId);
        return Unit.Value;
    }
}
