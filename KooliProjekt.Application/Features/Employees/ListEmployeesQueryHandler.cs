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

namespace KooliProjekt.Application.Features.Employees
{
    public class ListEmployeesQueryHandler : IRequestHandler<ListEmployeesQuery, OperationResult<PagedResult<EmployeeListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListEmployeesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<EmployeeListItemDto>>> Handle(ListEmployeesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<EmployeeListItemDto>>();

            response.Value = await _unitOfWork.Employees.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new EmployeeListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    DepartmentName = _unitOfWork.Departments.Query().Where(t => t.Id == x.DepartmentId).Select(t => t.Name).FirstOrDefault(),
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
