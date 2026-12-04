using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Refunds
{
    public class SaveRefundCommandHandler : IRequestHandler<SaveRefundCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveRefundCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveRefundCommand request, CancellationToken cancellationToken)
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

            Refund entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.Refunds.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new Refund();
                _unitOfWork.Refunds.Add(entity);
            }

            entity.PaymentId = request.Data.PaymentId;
            entity.Amount = request.Data.Amount;
            entity.Reason = request.Data.Reason;
            entity.Status = request.Data.Status;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
