using MediatR;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Users.Queries;

/// <summary>
/// Query to search for users by name or email
/// </summary>
public record SearchUsersQuery : IRequest<IReadOnlyList<User>>
{
    public string SearchTerm { get; init; } = string.Empty;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
