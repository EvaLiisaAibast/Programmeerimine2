using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IReturnLineRepository : IBaseRepository<ReturnLine>
    {
    }

    public class ReturnLineRepository : BaseRepository<ReturnLine>, IReturnLineRepository
    {
        public ReturnLineRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
