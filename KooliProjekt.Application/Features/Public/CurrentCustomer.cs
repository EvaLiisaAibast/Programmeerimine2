using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Resolves the customer profile that belongs to the user who sent the request.
    /// Every handler in the Public feature starts from here, so a user can only ever
    /// work with the data that is linked to his own account.
    /// </summary>
    public class CurrentCustomer
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public CurrentCustomer(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public int? UserId()
        {
            return _userProvider.UserId();
        }

        public async Task<Customer> GetAsync(CancellationToken cancellationToken)
        {
            var customerId = await CustomerIdAsync(cancellationToken);

            if (customerId == null)
            {
                return null;
            }

            return await _unitOfWork.Customers.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == customerId.Value, cancellationToken);
        }

        public async Task<Customer> GetForUpdateAsync(CancellationToken cancellationToken)
        {
            var customerId = await CustomerIdAsync(cancellationToken);

            if (customerId == null)
            {
                return null;
            }

            return await _unitOfWork.Customers.Query()
                .FirstOrDefaultAsync(x => x.Id == customerId.Value, cancellationToken);
        }

        private async Task<int?> CustomerIdAsync(CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return null;
            }

            return await _unitOfWork.Users.Query()
                .AsNoTracking()
                .Where(x => x.Id == userId.Value)
                .Select(x => x.CustomerId)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
