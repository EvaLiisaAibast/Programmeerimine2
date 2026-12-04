using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IOrderStatusHistoryRepository : IBaseRepository<OrderStatusHistory>
    {
    }

    public class OrderStatusHistoryRepository : BaseRepository<OrderStatusHistory>, IOrderStatusHistoryRepository
    {
        public OrderStatusHistoryRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
