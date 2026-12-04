using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.WishlistItems
{
    public class ListWishlistItemsQueryHandler : IRequestHandler<ListWishlistItemsQuery, OperationResult<PagedResult<WishlistItemListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListWishlistItemsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<WishlistItemListItemDto>>> Handle(ListWishlistItemsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<WishlistItemListItemDto>>();

            response.Value = await _unitOfWork.WishlistItems.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new WishlistItemListItemDto
                {
                    Id = x.Id,
                    WishlistName = _unitOfWork.Wishlists.Query().Where(t => t.Id == x.WishlistId).Select(t => t.Name).FirstOrDefault(),
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    AddedAt = x.AddedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
