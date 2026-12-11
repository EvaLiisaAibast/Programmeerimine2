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

namespace KooliProjekt.Application.Features.EmployeeRoles
{
    public class ListEmployeeRolesQueryHandler : IRequestHandler<ListEmployeeRolesQuery, OperationResult<PagedResult<EmployeeRoleListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListEmployeeRolesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<EmployeeRoleListItemDto>>> Handle(ListEmployeeRolesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<EmployeeRoleListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<EmployeeRoleListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.EmployeeRoles.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Role.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                query = query.Where(x => x.Role == request.Role);
            }

            if (request.EmployeeId.HasValue)
            {
                query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new EmployeeRoleListItemDto
                {
                    Id = x.Id,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                    Role = x.Role,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
