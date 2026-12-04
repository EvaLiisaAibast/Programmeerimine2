using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IReviewResponseRepository : IBaseRepository<ReviewResponse>
    {
    }

    public class ReviewResponseRepository : BaseRepository<ReviewResponse>, IReviewResponseRepository
    {
        public ReviewResponseRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
