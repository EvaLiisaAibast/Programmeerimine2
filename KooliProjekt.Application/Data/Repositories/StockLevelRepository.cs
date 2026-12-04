using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IStockLevelRepository : IBaseRepository<StockLevel>
    {
    }

    public class StockLevelRepository : BaseRepository<StockLevel>, IStockLevelRepository
    {
        public StockLevelRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
