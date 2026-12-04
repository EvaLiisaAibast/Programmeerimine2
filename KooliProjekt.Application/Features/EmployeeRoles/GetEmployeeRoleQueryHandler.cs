using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.EmployeeRoles
{
    public class GetEmployeeRoleQueryHandler : IRequestHandler<GetEmployeeRoleQuery, OperationResult<EmployeeRoleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetEmployeeRoleQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<EmployeeRoleDto>> Handle(GetEmployeeRoleQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<EmployeeRoleDto>();

            response.Value = await _unitOfWork.EmployeeRoles.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new EmployeeRoleDto
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                    Role = x.Role,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
