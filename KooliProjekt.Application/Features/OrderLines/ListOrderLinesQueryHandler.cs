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

namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQueryHandler : IRequestHandler<ListOrderLinesQuery, OperationResult<PagedResult<OrderLineListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListOrderLinesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<OrderLineListItemDto>>> Handle(ListOrderLinesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<OrderLineListItemDto>>();

            response.Value = await _unitOfWork.OrderLines.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new OrderLineListItemDto
                {
                    Id = x.Id,
                    OrderId = x.OrderId,
                    ProductName = x.ProductName,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    Amount = x.Amount,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
