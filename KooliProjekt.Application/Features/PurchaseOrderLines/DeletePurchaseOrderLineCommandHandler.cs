using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.PurchaseOrderLines
{
    public class DeletePurchaseOrderLineCommandHandler : IRequestHandler<DeletePurchaseOrderLineCommand, OperationResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePurchaseOrderLineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<bool>> Handle(DeletePurchaseOrderLineCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<bool>();

            if (request.Id <= 0)
            {
                return response.AddError("Id peab olema suurem kui 0.");
            }

            var entity = await _unitOfWork.PurchaseOrderLines.Query().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                return response.AddError("Kirjet ei leitud.");
            }

            _unitOfWork.PurchaseOrderLines.Remove(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = true;

            return response;
        }
    }
}
