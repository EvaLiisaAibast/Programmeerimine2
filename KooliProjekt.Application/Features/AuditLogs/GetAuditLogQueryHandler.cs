using System.Linq;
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
    public class GetAuditLogQueryHandler : IRequestHandler<GetAuditLogQuery, OperationResult<AuditLogDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAuditLogQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<AuditLogDto>> Handle(GetAuditLogQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<AuditLogDto>();

            response.Value = await _unitOfWork.AuditLogs.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new AuditLogDto
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                    ObjectType = x.ObjectType,
                    ObjectId = x.ObjectId,
                    Action = x.Action,
                    OldValue = x.OldValue,
                    NewValue = x.NewValue,
                    IpAddress = x.IpAddress,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
