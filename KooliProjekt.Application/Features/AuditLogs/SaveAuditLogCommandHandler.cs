using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.AuditLogs
{
    public class SaveAuditLogCommandHandler : IRequestHandler<SaveAuditLogCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveAuditLogCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveAuditLogCommand request, CancellationToken cancellationToken)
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

            AuditLog entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.AuditLogs.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new AuditLog();
                _unitOfWork.AuditLogs.Add(entity);
            }

            entity.EmployeeId = request.Data.EmployeeId;
            entity.ObjectType = request.Data.ObjectType;
            entity.ObjectId = request.Data.ObjectId;
            entity.Action = request.Data.Action;
            entity.OldValue = request.Data.OldValue;
            entity.NewValue = request.Data.NewValue;
            entity.IpAddress = request.Data.IpAddress;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
