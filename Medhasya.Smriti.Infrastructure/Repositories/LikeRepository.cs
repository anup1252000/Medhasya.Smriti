using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class LikeRepository : GenericRepository<Like>
{
    public LikeRepository(ApplicationDbContext context) : base(context) { }
}
