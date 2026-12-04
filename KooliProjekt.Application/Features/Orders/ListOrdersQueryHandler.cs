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

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, OperationResult<PagedResult<OrderListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListOrdersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<OrderListItemDto>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<OrderListItemDto>>();

            response.Value = await _unitOfWork.Orders.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new OrderListItemDto
                {
                    Id = x.Id,
                    OrderNumber = x.OrderNumber,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    OrderDate = x.OrderDate,
                    Amount = x.Amount,
                    Status = x.Status,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
