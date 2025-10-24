using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Commands;

public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand>
{
    private readonly IPostRepository _postRepository;

    public UpdatePostCommandHandler(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Content cannot be empty", nameof(request.Content));

        var post = await _postRepository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Post with ID {request.Id} not found");

        if (post.UserId != request.UserId)
            throw new UnauthorizedAccessException("User is not authorized to update this post");

        post.Content = request.Content;
        post.MediaUrl = request.MediaUrl;
        post.UpdatedAt = DateTime.UtcNow;

        await _postRepository.UpdateAsync(post);
    }
}