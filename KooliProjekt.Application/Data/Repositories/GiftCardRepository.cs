using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IGiftCardRepository : IBaseRepository<GiftCard>
    {
    }

    public class GiftCardRepository : BaseRepository<GiftCard>, IGiftCardRepository
    {
        public GiftCardRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
