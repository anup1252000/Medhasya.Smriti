using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Repositories;
using MediatR;

namespace Medhasya.Smriti.Application.Users.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, User>
{
    private readonly IUserRepository _userRepository;
    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<User> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Headline = request.Headline,
            About = request.About,
            Location = request.Location,
            ProfileImageUrl = request.ProfileImageUrl,
            CreatedAt = DateTime.UtcNow
        };
        await _userRepository.AddAsync(user);
        return user;
    }
}
