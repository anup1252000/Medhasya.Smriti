using MediatR;

namespace Medhasya.Smriti.Application.Notifications.Commands;

public class MarkAllAsReadCommand : IRequest<Unit>
{
    public Guid UserId { get; set; }
}
