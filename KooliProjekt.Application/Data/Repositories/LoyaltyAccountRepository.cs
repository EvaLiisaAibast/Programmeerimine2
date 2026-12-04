using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ILoyaltyAccountRepository : IBaseRepository<LoyaltyAccount>
    {
    }

    public class LoyaltyAccountRepository : BaseRepository<LoyaltyAccount>, ILoyaltyAccountRepository
    {
        public LoyaltyAccountRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
