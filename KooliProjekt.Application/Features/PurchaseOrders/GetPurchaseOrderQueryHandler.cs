using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.PurchaseOrders
{
    public class GetPurchaseOrderQueryHandler : IRequestHandler<GetPurchaseOrderQuery, OperationResult<PurchaseOrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPurchaseOrderQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PurchaseOrderDto>> Handle(GetPurchaseOrderQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PurchaseOrderDto>();

            response.Value = await _unitOfWork.PurchaseOrders.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new PurchaseOrderDto
                {
                    Id = x.Id,
                    SupplierId = x.SupplierId,
                    SupplierName = _unitOfWork.Suppliers.Query().Where(t => t.Id == x.SupplierId).Select(t => t.Name).FirstOrDefault(),
                    WarehouseId = x.WarehouseId,
                    WarehouseName = _unitOfWork.Warehouses.Query().Where(t => t.Id == x.WarehouseId).Select(t => t.Name).FirstOrDefault(),
                    OrderedAt = x.OrderedAt,
                    ExpectedAt = x.ExpectedAt,
                    Status = x.Status,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
