using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IWarehouseRepository : IBaseRepository<Warehouse>
    {
    }

    public class WarehouseRepository : BaseRepository<Warehouse>, IWarehouseRepository
    {
        public WarehouseRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
