using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ISupportTicketRepository : IBaseRepository<SupportTicket>
    {
    }

    public class SupportTicketRepository : BaseRepository<SupportTicket>, ISupportTicketRepository
    {
        public SupportTicketRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
