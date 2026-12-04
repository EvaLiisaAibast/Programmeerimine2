using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IStockMovementRepository : IBaseRepository<StockMovement>
    {
    }

    public class StockMovementRepository : BaseRepository<StockMovement>, IStockMovementRepository
    {
        public StockMovementRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
