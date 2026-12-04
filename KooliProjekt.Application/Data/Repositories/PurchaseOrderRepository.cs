using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPurchaseOrderRepository : IBaseRepository<PurchaseOrder>
    {
    }

    public class PurchaseOrderRepository : BaseRepository<PurchaseOrder>, IPurchaseOrderRepository
    {
        public PurchaseOrderRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
