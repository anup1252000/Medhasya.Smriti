using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}
