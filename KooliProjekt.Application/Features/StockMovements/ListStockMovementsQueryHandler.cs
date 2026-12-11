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

namespace KooliProjekt.Application.Features.StockMovements
{
    public class ListStockMovementsQueryHandler : IRequestHandler<ListStockMovementsQuery, OperationResult<PagedResult<StockMovementListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListStockMovementsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<StockMovementListItemDto>>> Handle(ListStockMovementsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<StockMovementListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<StockMovementListItemDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<StockMovementListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<StockMovementListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.StockMovements.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Type.Contains(search) || x.Reason.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                query = query.Where(x => x.Type == request.Type);
            }

            if (request.StockLevelId.HasValue)
            {
                query = query.Where(x => x.StockLevelId == request.StockLevelId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Quantity >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Quantity <= request.MaxAmount.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new StockMovementListItemDto
                {
                    Id = x.Id,
                    StockLevelId = x.StockLevelId,
                    Type = x.Type,
                    Quantity = x.Quantity,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
