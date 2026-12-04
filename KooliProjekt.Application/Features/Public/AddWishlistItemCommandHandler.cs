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
    public class AddWishlistItemCommandHandler : IRequestHandler<AddWishlistItemCommand, OperationResult<int>>
    {
        private const string DefaultWishlistName = "Soovid";

        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public AddWishlistItemCommandHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<int>> Handle(AddWishlistItemCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            var variant = await _unitOfWork.ProductVariants.Query()
                .FirstOrDefaultAsync(x => x.Id == request.VariantId && x.Status == "Active", cancellationToken);

            if (variant == null)
            {
                return response.AddError("Valitud toode ei ole saadaval.");
            }

            var product = await _unitOfWork.Products.Query()
                .FirstOrDefaultAsync(x => x.Id == variant.ProductId && x.Status == "Active", cancellationToken);

            if (product == null)
            {
                return response.AddError("Valitud toode ei ole saadaval.");
            }

            var wishlist = await _unitOfWork.Wishlists.Query()
                .Where(x => x.CustomerId == customer.Id)
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (wishlist == null)
            {
                wishlist = new Wishlist
                {
                    CustomerId = customer.Id,
                    Name = DefaultWishlistName,
                    CreatedAt = DateTime.UtcNow
                };

                _unitOfWork.Wishlists.Add(wishlist);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var alreadyAdded = await _unitOfWork.WishlistItems.Query()
                .AnyAsync(x => x.WishlistId == wishlist.Id && x.VariantId == variant.Id, cancellationToken);

            if (alreadyAdded)
            {
                return response.AddError("See toode on juba soovinimekirjas.");
            }

            var item = new WishlistItem
            {
                WishlistId = wishlist.Id,
                VariantId = variant.Id,
                AddedAt = DateTime.UtcNow
            };

            _unitOfWork.WishlistItems.Add(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = item.Id;

            return response;
        }
    }
}
