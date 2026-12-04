using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.StockLevels
{
    public class GetStockLevelQueryHandler : IRequestHandler<GetStockLevelQuery, OperationResult<StockLevelDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetStockLevelQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<StockLevelDto>> Handle(GetStockLevelQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<StockLevelDto>();

            response.Value = await _unitOfWork.StockLevels.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new StockLevelDto
                {
                    Id = x.Id,
                    WarehouseId = x.WarehouseId,
                    WarehouseName = _unitOfWork.Warehouses.Query().Where(t => t.Id == x.WarehouseId).Select(t => t.Name).FirstOrDefault(),
                    VariantId = x.VariantId,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    Quantity = x.Quantity,
                    Reserved = x.Reserved,
                    MinimumStock = x.MinimumStock,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
