using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IGoodsReceiptRepository : IBaseRepository<GoodsReceipt>
    {
    }

    public class GoodsReceiptRepository : BaseRepository<GoodsReceipt>, IGoodsReceiptRepository
    {
        public GoodsReceiptRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
