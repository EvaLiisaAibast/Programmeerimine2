using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Shipments
{
    public class GetShipmentQueryHandler : IRequestHandler<GetShipmentQuery, OperationResult<ShipmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetShipmentQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ShipmentDto>> Handle(GetShipmentQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ShipmentDto>();

            response.Value = await _unitOfWork.Shipments.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ShipmentDto
                {
                    Id = x.Id,
                    OrderId = x.OrderId,
                    OrderNumber = _unitOfWork.Orders.Query().Where(t => t.Id == x.OrderId).Select(t => t.OrderNumber).FirstOrDefault(),
                    WarehouseId = x.WarehouseId,
                    WarehouseName = _unitOfWork.Warehouses.Query().Where(t => t.Id == x.WarehouseId).Select(t => t.Name).FirstOrDefault(),
                    CarrierId = x.CarrierId,
                    CarrierName = _unitOfWork.Carriers.Query().Where(t => t.Id == x.CarrierId).Select(t => t.Name).FirstOrDefault(),
                    TrackingNumber = x.TrackingNumber,
                    SentAt = x.SentAt,
                    EstimatedDelivery = x.EstimatedDelivery,
                    DeliveredAt = x.DeliveredAt,
                    Status = x.Status,
                    Trackings = _unitOfWork.ShipmentTrackings.Query()
                        .Where(c => c.ShipmentId == x.Id)
                        .OrderBy(c => c.Id)
                        .Select(c => new ShipmentTrackingDto
                        {
                            Id = c.Id,
                            ShipmentId = c.ShipmentId,
                            Status = c.Status,
                            Location = c.Location,
                            Timestamp = c.Timestamp,
                        })
                        .ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
