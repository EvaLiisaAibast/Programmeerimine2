using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IReturnRequestRepository : IBaseRepository<ReturnRequest>
    {
    }

    public class ReturnRequestRepository : BaseRepository<ReturnRequest>, IReturnRequestRepository
    {
        public ReturnRequestRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
