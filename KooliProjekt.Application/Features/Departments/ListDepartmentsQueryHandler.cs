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

namespace KooliProjekt.Application.Features.Departments
{
    public class ListDepartmentsQueryHandler : IRequestHandler<ListDepartmentsQuery, OperationResult<PagedResult<DepartmentListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListDepartmentsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<DepartmentListItemDto>>> Handle(ListDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<DepartmentListItemDto>>();

            response.Value = await _unitOfWork.Departments.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new DepartmentListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
