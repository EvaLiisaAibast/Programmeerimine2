using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ReturnRequests
{
    public class SaveReturnRequestCommandHandler : IRequestHandler<SaveReturnRequestCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveReturnRequestCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveReturnRequestCommand request, CancellationToken cancellationToken)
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

            ReturnRequest entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.ReturnRequests.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new ReturnRequest();
                _unitOfWork.ReturnRequests.Add(entity);
            }

            entity.OrderId = request.Data.OrderId;
            entity.Status = request.Data.Status;
            entity.Reason = request.Data.Reason;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
