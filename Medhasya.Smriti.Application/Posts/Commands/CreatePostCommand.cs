using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

public record CreatePostCommand : IRequest<Guid>
{
    public Guid UserId { get; init; }
    public string Content { get; init; } = string.Empty;
    public string? MediaUrl { get; init; }
}