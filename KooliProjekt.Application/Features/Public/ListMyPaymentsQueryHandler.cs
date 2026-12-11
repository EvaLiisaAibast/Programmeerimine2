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
    public class ListMyPaymentsQueryHandler : IRequestHandler<ListMyPaymentsQuery, OperationResult<PagedResult<MyPaymentDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public ListMyPaymentsQueryHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<PagedResult<MyPaymentDto>>> Handle(ListMyPaymentsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<MyPaymentDto>>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            var customerOrderIds = _unitOfWork.Orders.Query()
                .Where(x => x.CustomerId == customer.Id)
                .Select(x => x.Id);

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<MyPaymentDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<MyPaymentDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Payments.Query()
                .AsNoTracking()
                .Where(x => customerOrderIds.Contains(x.OrderId));

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (!string.IsNullOrWhiteSpace(request.Method))
            {
                query = query.Where(x => x.Method == request.Method);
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
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }

            response.Value = await query
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new MyPaymentDto
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    Method = x.Method,
                    Status = x.Status,
                    TransactionReference = x.TransactionReference,
                    CreatedAt = x.CreatedAt
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
