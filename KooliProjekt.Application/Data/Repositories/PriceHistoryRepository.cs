using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPriceHistoryRepository : IBaseRepository<PriceHistory>
    {
    }

    public class PriceHistoryRepository : BaseRepository<PriceHistory>, IPriceHistoryRepository
    {
        public PriceHistoryRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
