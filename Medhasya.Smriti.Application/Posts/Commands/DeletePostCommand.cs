using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

public record DeletePostCommand : IRequest
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
}