using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Search.Filters;

namespace Medhasya.Smriti.Application.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<User> Items, int Total)> SearchPeopleAsync(PeopleSearchFilter filter);

    Task<IReadOnlyList<User>> GetSearchSuggestionsAsync(string searchTerm, int maxResults);
}
