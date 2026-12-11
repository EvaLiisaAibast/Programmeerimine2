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

namespace KooliProjekt.Application.Features.Shipments
{
    public class ListShipmentsQueryHandler : IRequestHandler<ListShipmentsQuery, OperationResult<PagedResult<ShipmentListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListShipmentsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ShipmentListItemDto>>> Handle(ListShipmentsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ShipmentListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<ShipmentListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ShipmentListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Shipments.Query().AsNoTracking();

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
                query = query.Where(x => x.TrackingNumber.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.OrderId.HasValue)
            {
                query = query.Where(x => x.OrderId == request.OrderId.Value);
            }

            if (request.CarrierId.HasValue)
            {
                query = query.Where(x => x.CarrierId == request.CarrierId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.SentAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.SentAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ShipmentListItemDto
                {
                    Id = x.Id,
                    OrderNumber = _unitOfWork.Orders.Query().Where(t => t.Id == x.OrderId).Select(t => t.OrderNumber).FirstOrDefault(),
                    CarrierName = _unitOfWork.Carriers.Query().Where(t => t.Id == x.CarrierId).Select(t => t.Name).FirstOrDefault(),
                    TrackingNumber = x.TrackingNumber,
                    Status = x.Status,
                    EstimatedDelivery = x.EstimatedDelivery,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
