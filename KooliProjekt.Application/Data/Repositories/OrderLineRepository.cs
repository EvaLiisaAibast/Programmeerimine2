using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IOrderLineRepository : IBaseRepository<OrderLine>
    {
    }

    public class OrderLineRepository : BaseRepository<OrderLine>, IOrderLineRepository
    {
        public OrderLineRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
