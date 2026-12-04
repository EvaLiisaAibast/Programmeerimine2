using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Wishlists
{
    public class GetWishlistQueryHandler : IRequestHandler<GetWishlistQuery, OperationResult<WishlistDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetWishlistQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<WishlistDto>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<WishlistDto>();

            response.Value = await _unitOfWork.Wishlists.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new WishlistDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Name = x.Name,
                    CreatedAt = x.CreatedAt,
                    Items = _unitOfWork.WishlistItems.Query()
                        .Where(c => c.WishlistId == x.Id)
                        .OrderBy(c => c.Id)
                        .Select(c => new WishlistItemDto
                        {
                            Id = c.Id,
                            WishlistId = c.WishlistId,
                            WishlistName = _unitOfWork.Wishlists.Query().Where(t => t.Id == c.WishlistId).Select(t => t.Name).FirstOrDefault(),
                            VariantId = c.VariantId,
                            VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == c.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                            AddedAt = c.AddedAt,
                        })
                        .ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
