using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ICustomerGroupRepository : IBaseRepository<CustomerGroup>
    {
    }

    public class CustomerGroupRepository : BaseRepository<CustomerGroup>, ICustomerGroupRepository
    {
        public CustomerGroupRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
