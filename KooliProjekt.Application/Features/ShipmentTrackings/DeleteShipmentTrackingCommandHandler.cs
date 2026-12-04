using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ShipmentTrackings
{
    public class DeleteShipmentTrackingCommandHandler : IRequestHandler<DeleteShipmentTrackingCommand, OperationResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteShipmentTrackingCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<bool>> Handle(DeleteShipmentTrackingCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<bool>();

            if (request.Id <= 0)
            {
                return response.AddError("Id peab olema suurem kui 0.");
            }

            var entity = await _unitOfWork.ShipmentTrackings.Query().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return response.AddError("Kirjet ei leitud.");
            }

            _unitOfWork.ShipmentTrackings.Remove(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = true;

            return response;
        }
    }
}
