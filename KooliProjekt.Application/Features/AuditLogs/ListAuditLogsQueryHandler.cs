using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.AuditLogs
{
    public class ListAuditLogsQueryHandler : IRequestHandler<ListAuditLogsQuery, OperationResult<PagedResult<AuditLogListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListAuditLogsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<AuditLogListItemDto>>> Handle(ListAuditLogsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<AuditLogListItemDto>>();

            response.Value = await _unitOfWork.AuditLogs.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new AuditLogListItemDto
                {
                    Id = x.Id,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                    ObjectType = x.ObjectType,
                    ObjectId = x.ObjectId,
                    Action = x.Action,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
