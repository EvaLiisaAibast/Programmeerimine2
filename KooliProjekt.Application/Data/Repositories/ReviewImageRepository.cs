using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IReviewImageRepository : IBaseRepository<ReviewImage>
    {
    }

    public class ReviewImageRepository : BaseRepository<ReviewImage>, IReviewImageRepository
    {
        public ReviewImageRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
