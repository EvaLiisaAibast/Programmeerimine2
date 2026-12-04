using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IOptionValueRepository : IBaseRepository<OptionValue>
    {
    }

    public class OptionValueRepository : BaseRepository<OptionValue>, IOptionValueRepository
    {
        public OptionValueRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
