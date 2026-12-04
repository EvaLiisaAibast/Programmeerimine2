using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IVatRateRepository : IBaseRepository<VatRate>
    {
    }

    public class VatRateRepository : BaseRepository<VatRate>, IVatRateRepository
    {
        public VatRateRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
