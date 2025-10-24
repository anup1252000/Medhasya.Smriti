using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Commands;

public class DeletePostCommandHandler : IRequestHandler<DeletePostCommand>
{
    private readonly IPostRepository _postRepository;

    public DeletePostCommandHandler(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task Handle(DeletePostCommand request, CancellationToken cancellationToken)
    {
        var post = await _postRepository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Post with ID {request.Id} not found");

        if (post.UserId != request.UserId)
            throw new UnauthorizedAccessException("User is not authorized to delete this post");

        await _postRepository.DeleteAsync(post);
    }
}