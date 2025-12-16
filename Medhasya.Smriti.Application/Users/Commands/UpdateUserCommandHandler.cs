using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Users.Commands;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, User>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.Id} not found");
        }

        // Update user fields
        user.Update(
            request.Email,
            request.FirstName,
            request.LastName,
            request.Headline,
            request.About,
            request.Location,
            request.ProfileImageUrl
        );

        // Save changes
        await _userRepository.UpdateAsync(user);

        // Get the updated user
        var updatedUser = await _userRepository.GetByIdAsync(request.Id);
        if (updatedUser == null)
        {
            throw new InvalidOperationException("Failed to retrieve updated user");
        }

        return updatedUser;
    }
}