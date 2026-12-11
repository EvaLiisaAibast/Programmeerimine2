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

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<WishlistItemListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<WishlistItemListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.WishlistItems.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.WishlistId.HasValue)
            {
                query = query.Where(x => x.WishlistId == request.WishlistId.Value);
            }

            if (request.VariantId.HasValue)
            {
                query = query.Where(x => x.VariantId == request.VariantId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.AddedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.AddedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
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
