using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ICarrierRepository : IBaseRepository<Carrier>
    {
    }

    public class CarrierRepository : BaseRepository<Carrier>, ICarrierRepository
    {
        public CarrierRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
