using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.WarehouseTransferLines
{
    public class SaveWarehouseTransferLineCommandHandler : IRequestHandler<SaveWarehouseTransferLineCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveWarehouseTransferLineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveWarehouseTransferLineCommand request, CancellationToken cancellationToken)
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

            WarehouseTransferLine entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.WarehouseTransferLines.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new WarehouseTransferLine();
                _unitOfWork.WarehouseTransferLines.Add(entity);
            }

            entity.TransferId = request.Data.TransferId;
            entity.VariantId = request.Data.VariantId;
            entity.Quantity = request.Data.Quantity;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
