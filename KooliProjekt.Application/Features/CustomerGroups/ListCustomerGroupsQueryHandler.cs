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

namespace KooliProjekt.Application.Features.CustomerGroups
{
    public class ListCustomerGroupsQueryHandler : IRequestHandler<ListCustomerGroupsQuery, OperationResult<PagedResult<CustomerGroupListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCustomerGroupsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CustomerGroupListItemDto>>> Handle(ListCustomerGroupsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CustomerGroupListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<CustomerGroupListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<CustomerGroupListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.CustomerGroups.Query().AsNoTracking();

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
                query = query.Where(x => x.GroupName.Contains(search));
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.DiscountPercent >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.DiscountPercent <= request.MaxAmount.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new CustomerGroupListItemDto
                {
                    Id = x.Id,
                    GroupName = x.GroupName,
                    DiscountPercent = x.DiscountPercent,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
