using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ILoyaltyPointsRepository : IBaseRepository<LoyaltyPoints>
    {
    }

    public class LoyaltyPointsRepository : BaseRepository<LoyaltyPoints>, ILoyaltyPointsRepository
    {
        public LoyaltyPointsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
