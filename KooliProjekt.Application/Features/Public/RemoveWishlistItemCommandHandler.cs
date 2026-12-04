using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class RemoveWishlistItemCommandHandler : IRequestHandler<RemoveWishlistItemCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public RemoveWishlistItemCommandHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<int>> Handle(RemoveWishlistItemCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            var wishlistIds = _unitOfWork.Wishlists.Query()
                .Where(x => x.CustomerId == customer.Id)
                .Select(x => x.Id);

            var item = await _unitOfWork.WishlistItems.Query()
                .FirstOrDefaultAsync(x => x.Id == request.WishlistItemId && wishlistIds.Contains(x.WishlistId), cancellationToken);

            if (item == null)
            {
                return response.AddError("Soovinimekirja rida ei leitud.");
            }

            _unitOfWork.WishlistItems.Remove(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = request.WishlistItemId;

            return response;
        }
    }
}
