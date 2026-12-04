using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IEmployeeRoleRepository : IBaseRepository<EmployeeRole>
    {
    }

    public class EmployeeRoleRepository : BaseRepository<EmployeeRole>, IEmployeeRoleRepository
    {
        public EmployeeRoleRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
