using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ICampaignRepository : IBaseRepository<Campaign>
    {
    }

    public class CampaignRepository : BaseRepository<Campaign>, ICampaignRepository
    {
        public CampaignRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
