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

namespace KooliProjekt.Application.Features.CartItems
{
    public class ListCartItemsQueryHandler : IRequestHandler<ListCartItemsQuery, OperationResult<PagedResult<CartItemListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCartItemsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CartItemListItemDto>>> Handle(ListCartItemsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CartItemListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<CartItemListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<CartItemListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.CartItems.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.CartId.HasValue)
            {
                query = query.Where(x => x.CartId == request.CartId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.UnitPrice >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.UnitPrice <= request.MaxAmount.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new CartItemListItemDto
                {
                    Id = x.Id,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    Amount = x.Quantity * x.UnitPrice,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
