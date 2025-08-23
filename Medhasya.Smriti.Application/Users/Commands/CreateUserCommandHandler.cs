using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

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
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"User with email {request.Email} already exists");
        }

        var user = EntityFactory.CreateUser(
            request.Email,
            request.FirstName,
            request.LastName,
            request.Headline,
            request.About,
            request.Location,
            request.ProfileImageUrl
        );

        await _userRepository.AddAsync(user);
        return user;
    }
}
