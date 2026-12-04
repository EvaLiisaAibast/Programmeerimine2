using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IExchangeRateRepository : IBaseRepository<ExchangeRate>
    {
    }

    public class ExchangeRateRepository : BaseRepository<ExchangeRate>, IExchangeRateRepository
    {
        public ExchangeRateRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
