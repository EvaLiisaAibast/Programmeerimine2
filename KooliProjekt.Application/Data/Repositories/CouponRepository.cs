using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ICouponRepository : IBaseRepository<Coupon>
    {
    }

    public class CouponRepository : BaseRepository<Coupon>, ICouponRepository
    {
        public CouponRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
