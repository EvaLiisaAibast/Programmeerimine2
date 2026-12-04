using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IRefundRepository : IBaseRepository<Refund>
    {
    }

    public class RefundRepository : BaseRepository<Refund>, IRefundRepository
    {
        public RefundRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
