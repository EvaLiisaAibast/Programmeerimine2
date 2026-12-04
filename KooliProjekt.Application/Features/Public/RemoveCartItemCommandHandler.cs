using System;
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
    public class RemoveCartItemCommandHandler : IRequestHandler<RemoveCartItemCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public RemoveCartItemCommandHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<int>> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            var cartIds = _unitOfWork.ShoppingCarts.Query()
                .Where(x => x.CustomerId == customer.Id)
                .Select(x => x.Id);

            var item = await _unitOfWork.CartItems.Query()
                .FirstOrDefaultAsync(x => x.Id == request.CartItemId && cartIds.Contains(x.CartId), cancellationToken);

            if (item == null)
            {
                return response.AddError("Ostukorvi rida ei leitud.");
            }

            _unitOfWork.CartItems.Remove(item);

            var cart = await _unitOfWork.ShoppingCarts.Query()
                .FirstOrDefaultAsync(x => x.Id == item.CartId, cancellationToken);

            if (cart != null)
            {
                cart.UpdatedAt = DateTime.UtcNow;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = request.CartItemId;

            return response;
        }
    }
}
