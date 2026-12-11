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

namespace KooliProjekt.Application.Features.OrderStatusHistories
{
    public class ListOrderStatusHistoriesQueryHandler : IRequestHandler<ListOrderStatusHistoriesQuery, OperationResult<PagedResult<OrderStatusHistoryListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListOrderStatusHistoriesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<OrderStatusHistoryListItemDto>>> Handle(ListOrderStatusHistoriesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<OrderStatusHistoryListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<OrderStatusHistoryListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<OrderStatusHistoryListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.OrderStatusHistories.Query().AsNoTracking();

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
                query = query.Where(x => x.OldStatus.Contains(search) || x.NewStatus.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.NewStatus))
            {
                query = query.Where(x => x.NewStatus == request.NewStatus);
            }

            if (request.OrderId.HasValue)
            {
                query = query.Where(x => x.OrderId == request.OrderId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.ModifiedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.ModifiedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new OrderStatusHistoryListItemDto
                {
                    Id = x.Id,
                    OrderNumber = _unitOfWork.Orders.Query().Where(t => t.Id == x.OrderId).Select(t => t.OrderNumber).FirstOrDefault(),
                    OldStatus = x.OldStatus,
                    NewStatus = x.NewStatus,
                    ModifiedAt = x.ModifiedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
