using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPurchaseOrderLineRepository : IBaseRepository<PurchaseOrderLine>
    {
    }

    public class PurchaseOrderLineRepository : BaseRepository<PurchaseOrderLine>, IPurchaseOrderLineRepository
    {
        public PurchaseOrderLineRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
