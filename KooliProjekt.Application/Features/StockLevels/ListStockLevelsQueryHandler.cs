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

            response.Value = await _unitOfWork.StockLevels.Query()
                .AsNoTracking()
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
