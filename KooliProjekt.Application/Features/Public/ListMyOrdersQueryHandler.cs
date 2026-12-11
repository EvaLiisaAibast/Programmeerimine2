using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class ListMyOrdersQueryHandler : IRequestHandler<ListMyOrdersQuery, OperationResult<PagedResult<MyOrderListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public ListMyOrdersQueryHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<PagedResult<MyOrderListItemDto>>> Handle(ListMyOrdersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<MyOrderListItemDto>>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<MyOrderListItemDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<MyOrderListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Orders.Query()
                .AsNoTracking()
                .Where(x => x.CustomerId == customer.Id);

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Amount >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Amount <= request.MaxAmount.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.OrderDate >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.OrderDate < request.ToDate.Value.Date.AddDays(1));
            }

            response.Value = await query
                .OrderByDescending(x => x.OrderDate)
                .Select(x => new MyOrderListItemDto
                {
                    Id = x.Id,
                    OrderNumber = x.OrderNumber,
                    OrderDate = x.OrderDate,
                    Status = x.Status,
                    Amount = x.Amount,
                    LineCount = _unitOfWork.OrderLines.Query().Count(l => l.OrderId == x.Id)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
