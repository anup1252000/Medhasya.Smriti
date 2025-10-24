using MediatR;
using Medhasya.Smriti.Application.Posts.Models;

namespace Medhasya.Smriti.Application.Posts.Queries;

public record GetPostByIdQuery : IRequest<PostDto>
{
    public Guid Id { get; init; }
    public Guid? CurrentUserId { get; init; }
}