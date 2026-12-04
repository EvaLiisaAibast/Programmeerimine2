using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.StockMovements
{
    public class SaveStockMovementCommandHandler : IRequestHandler<SaveStockMovementCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveStockMovementCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveStockMovementCommand request, CancellationToken cancellationToken)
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

            StockMovement entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.StockMovements.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new StockMovement();
                _unitOfWork.StockMovements.Add(entity);
            }

            entity.StockLevelId = request.Data.StockLevelId;
            entity.Type = request.Data.Type;
            entity.Quantity = request.Data.Quantity;
            entity.Reason = request.Data.Reason;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
