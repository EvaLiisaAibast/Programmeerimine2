using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IShipmentTrackingRepository : IBaseRepository<ShipmentTracking>
    {
    }

    public class ShipmentTrackingRepository : BaseRepository<ShipmentTracking>, IShipmentTrackingRepository
    {
        public ShipmentTrackingRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
