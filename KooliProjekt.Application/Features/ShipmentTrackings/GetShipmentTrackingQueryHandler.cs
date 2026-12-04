using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ShipmentTrackings
{
    public class GetShipmentTrackingQueryHandler : IRequestHandler<GetShipmentTrackingQuery, OperationResult<ShipmentTrackingDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetShipmentTrackingQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ShipmentTrackingDto>> Handle(GetShipmentTrackingQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ShipmentTrackingDto>();

            response.Value = await _unitOfWork.ShipmentTrackings.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ShipmentTrackingDto
                {
                    Id = x.Id,
                    ShipmentId = x.ShipmentId,
                    Status = x.Status,
                    Location = x.Location,
                    Timestamp = x.Timestamp,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
