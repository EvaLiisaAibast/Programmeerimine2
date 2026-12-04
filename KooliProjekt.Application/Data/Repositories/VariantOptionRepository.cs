using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IVariantOptionRepository : IBaseRepository<VariantOption>
    {
    }

    public class VariantOptionRepository : BaseRepository<VariantOption>, IVariantOptionRepository
    {
        public VariantOptionRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
