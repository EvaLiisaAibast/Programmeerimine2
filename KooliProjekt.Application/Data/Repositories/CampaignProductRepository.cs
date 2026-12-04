using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ICampaignProductRepository : IBaseRepository<CampaignProduct>
    {
    }

    public class CampaignProductRepository : BaseRepository<CampaignProduct>, ICampaignProductRepository
    {
        public CampaignProductRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
