using MediatR;

namespace Medhasya.Smriti.Application.Notifications.Queries;

public class GetUnreadCountQuery : IRequest<int>
{
    public Guid UserId { get; set; }
}
