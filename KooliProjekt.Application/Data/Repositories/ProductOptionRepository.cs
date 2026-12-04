using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IProductOptionRepository : IBaseRepository<ProductOption>
    {
    }

    public class ProductOptionRepository : BaseRepository<ProductOption>, IProductOptionRepository
    {
        public ProductOptionRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
