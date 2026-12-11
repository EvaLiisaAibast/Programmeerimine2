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

namespace KooliProjekt.Application.Features.ShipmentTrackings
{
    public class ListShipmentTrackingsQueryHandler : IRequestHandler<ListShipmentTrackingsQuery, OperationResult<PagedResult<ShipmentTrackingListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListShipmentTrackingsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ShipmentTrackingListItemDto>>> Handle(ListShipmentTrackingsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ShipmentTrackingListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<ShipmentTrackingListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ShipmentTrackingListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ShipmentTrackings.Query().AsNoTracking();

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
                query = query.Where(x => x.Status.Contains(search) || x.Location.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.ShipmentId.HasValue)
            {
                query = query.Where(x => x.ShipmentId == request.ShipmentId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.Timestamp >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.Timestamp < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ShipmentTrackingListItemDto
                {
                    Id = x.Id,
                    ShipmentId = x.ShipmentId,
                    Status = x.Status,
                    Location = x.Location,
                    Timestamp = x.Timestamp,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
