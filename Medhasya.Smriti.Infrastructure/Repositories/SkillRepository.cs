using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class SkillRepository : GenericRepository<Skill>
{
    public SkillRepository(ApplicationDbContext context) : base(context) { }
}
