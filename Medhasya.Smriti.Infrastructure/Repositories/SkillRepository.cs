using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class SkillRepository : GenericRepository<Skill>
{
    public SkillRepository(ApplicationDbContext context, IMemoryCache cache) 
        : base(context, cache) { }
}
