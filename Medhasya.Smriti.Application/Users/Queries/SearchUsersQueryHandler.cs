using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Users.Queries;

/// <summary>
/// Handler for searching users by name or email
/// </summary>
public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, IReadOnlyList<User>>
{
    private readonly IUserRepository _userRepository;

    public SearchUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<User>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            return Array.Empty<User>();
        }

        var users = await _userRepository.SearchUsersAsync(
            request.SearchTerm,
            request.PageNumber,
            request.PageSize);

        return users;
    }
}
