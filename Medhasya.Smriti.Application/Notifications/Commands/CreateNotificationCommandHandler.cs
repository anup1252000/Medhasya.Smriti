using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, Guid>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUserRepository _userRepository;

    public CreateNotificationCommandHandler(
        INotificationRepository notificationRepository,
        IUserRepository userRepository)
    {
        _notificationRepository = notificationRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        // Verify sender exists
        var sender = await _userRepository.GetByIdAsync(request.SenderId)
            ?? throw new KeyNotFoundException($"User with ID {request.SenderId} not found");

        // Verify receiver exists
        var receiver = await _userRepository.GetByIdAsync(request.ReceiverId)
            ?? throw new KeyNotFoundException($"User with ID {request.ReceiverId} not found");

        var notification = new Notification
        {
            SenderId = request.SenderId,
            ReceiverId = request.ReceiverId,
            Type = request.Type,
            Title = request.Title,
            Message = request.Message,
            Data = request.Data,
            RelatedEntityId = request.RelatedEntityId,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
        return notification.Id;
    }
}
