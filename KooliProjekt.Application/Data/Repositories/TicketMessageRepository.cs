using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITicketMessageRepository : IBaseRepository<TicketMessage>
    {
    }

    public class TicketMessageRepository : BaseRepository<TicketMessage>, ITicketMessageRepository
    {
        public TicketMessageRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
