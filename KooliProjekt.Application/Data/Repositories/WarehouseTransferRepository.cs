using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IWarehouseTransferRepository : IBaseRepository<WarehouseTransfer>
    {
    }

    public class WarehouseTransferRepository : BaseRepository<WarehouseTransfer>, IWarehouseTransferRepository
    {
        public WarehouseTransferRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
