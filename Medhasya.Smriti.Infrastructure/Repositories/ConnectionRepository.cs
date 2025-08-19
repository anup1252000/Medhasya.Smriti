using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class ConnectionRepository : GenericRepository<Connection>
{
    public ConnectionRepository(ApplicationDbContext context) : base(context) { }
}
