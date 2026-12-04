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

            response.Value = await _unitOfWork.ShipmentTrackings.Query()
                .AsNoTracking()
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
