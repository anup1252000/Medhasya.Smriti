using Medhasya.Smriti.Domain.Entities;
using MediatR;

namespace Medhasya.Smriti.Application.Users.Queries;

public class GetUserByIdQuery : IRequest<User?>
{
    public Guid Id { get; set; }
    public GetUserByIdQuery(Guid id) => Id = id;
}
