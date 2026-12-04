using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IProductVideoRepository : IBaseRepository<ProductVideo>
    {
    }

    public class ProductVideoRepository : BaseRepository<ProductVideo>, IProductVideoRepository
    {
        public ProductVideoRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
