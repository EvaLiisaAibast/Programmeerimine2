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

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<DepartmentListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Departments.Query().AsNoTracking();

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
                query = query.Where(x => x.Name.Contains(search));
            }
            response.Value = await query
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
