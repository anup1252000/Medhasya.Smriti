using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class PostRepository : GenericRepository<Post>
{
    public PostRepository(ApplicationDbContext context) : base(context) { }
}
