using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IProductVariantRepository : IBaseRepository<ProductVariant>
    {
    }

    public class ProductVariantRepository : BaseRepository<ProductVariant>, IProductVariantRepository
    {
        public ProductVariantRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
