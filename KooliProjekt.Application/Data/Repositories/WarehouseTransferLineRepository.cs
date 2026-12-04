using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IWarehouseTransferLineRepository : IBaseRepository<WarehouseTransferLine>
    {
    }

    public class WarehouseTransferLineRepository : BaseRepository<WarehouseTransferLine>, IWarehouseTransferLineRepository
    {
        public WarehouseTransferLineRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
