using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class EducationRepository : GenericRepository<Education>
{
    public EducationRepository(ApplicationDbContext context) : base(context) { }
}
