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

namespace KooliProjekt.Application.Features.Customers
{
    public class ListCustomersQueryHandler : IRequestHandler<ListCustomersQuery, OperationResult<PagedResult<CustomerListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCustomersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CustomerListItemDto>>> Handle(ListCustomersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CustomerListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<CustomerListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<CustomerListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Customers.Query().AsNoTracking();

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
                query = query.Where(x => x.Email.Contains(search) || x.FirstName.Contains(search) || x.LastName.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new CustomerListItemDto
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
