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

namespace KooliProjekt.Application.Features.StockLevels
{
    public class ListStockLevelsQueryHandler : IRequestHandler<ListStockLevelsQuery, OperationResult<PagedResult<StockLevelListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListStockLevelsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<StockLevelListItemDto>>> Handle(ListStockLevelsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<StockLevelListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<StockLevelListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<StockLevelListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.StockLevels.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.WarehouseId.HasValue)
            {
                query = query.Where(x => x.WarehouseId == request.WarehouseId.Value);
            }

            if (request.VariantId.HasValue)
            {
                query = query.Where(x => x.VariantId == request.VariantId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Quantity >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Quantity <= request.MaxAmount.Value);
            }

            if (request.OnlyEmpty.HasValue)
            {
                query = query.Where(x => (x.Quantity == 0) == request.OnlyEmpty.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new StockLevelListItemDto
                {
                    Id = x.Id,
                    WarehouseName = _unitOfWork.Warehouses.Query().Where(t => t.Id == x.WarehouseId).Select(t => t.Name).FirstOrDefault(),
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    Quantity = x.Quantity,
                    Reserved = x.Reserved,
                    MinimumStock = x.MinimumStock,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
