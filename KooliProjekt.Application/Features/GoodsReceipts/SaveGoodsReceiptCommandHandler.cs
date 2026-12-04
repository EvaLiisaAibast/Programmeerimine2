using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.GoodsReceipts
{
    public class SaveGoodsReceiptCommandHandler : IRequestHandler<SaveGoodsReceiptCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveGoodsReceiptCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveGoodsReceiptCommand request, CancellationToken cancellationToken)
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

            GoodsReceipt entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.GoodsReceipts.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new GoodsReceipt();
                _unitOfWork.GoodsReceipts.Add(entity);
            }

            entity.PurchaseOrderLineId = request.Data.PurchaseOrderLineId;
            entity.Quantity = request.Data.Quantity;
            entity.CreatedAt = request.Data.CreatedAt;
            entity.EmployeeId = request.Data.EmployeeId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
