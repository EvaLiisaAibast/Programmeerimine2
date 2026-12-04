using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.OrderStatusHistories
{
    public class SaveOrderStatusHistoryCommandHandler : IRequestHandler<SaveOrderStatusHistoryCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveOrderStatusHistoryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveOrderStatusHistoryCommand request, CancellationToken cancellationToken)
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

            OrderStatusHistory entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.OrderStatusHistories.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new OrderStatusHistory();
                _unitOfWork.OrderStatusHistories.Add(entity);
            }

            entity.OrderId = request.Data.OrderId;
            entity.OldStatus = request.Data.OldStatus;
            entity.NewStatus = request.Data.NewStatus;
            entity.ModifiedAt = request.Data.ModifiedAt;
            entity.ChangedBy = request.Data.ChangedBy;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
