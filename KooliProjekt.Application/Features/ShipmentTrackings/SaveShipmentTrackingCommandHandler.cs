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
    public class SaveShipmentTrackingCommandHandler : IRequestHandler<SaveShipmentTrackingCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveShipmentTrackingCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveShipmentTrackingCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            if (request.Data == null)
            {
                return response.AddError("Andmed puuduvad.");
            }

            if (request.Data.Id < 0)
            {
                return response.AddError("Id ei tohi olla negatiivne.");
            }

            ShipmentTracking entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.ShipmentTrackings.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new ShipmentTracking();
                _unitOfWork.ShipmentTrackings.Add(entity);
            }

            entity.ShipmentId = request.Data.ShipmentId;
            entity.Status = request.Data.Status;
            entity.Location = request.Data.Location;
            entity.Timestamp = request.Data.Timestamp;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
