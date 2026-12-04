using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IWishlistItemRepository : IBaseRepository<WishlistItem>
    {
    }

    public class WishlistItemRepository : BaseRepository<WishlistItem>, IWishlistItemRepository
    {
        public WishlistItemRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
