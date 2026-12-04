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

namespace KooliProjekt.Application.Features.ReturnRequests
{
    public class ListReturnRequestsQueryHandler : IRequestHandler<ListReturnRequestsQuery, OperationResult<PagedResult<ReturnRequestListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListReturnRequestsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ReturnRequestListItemDto>>> Handle(ListReturnRequestsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ReturnRequestListItemDto>>();

            response.Value = await _unitOfWork.ReturnRequests.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new ReturnRequestListItemDto
                {
                    Id = x.Id,
                    OrderNumber = _unitOfWork.Orders.Query().Where(t => t.Id == x.OrderId).Select(t => t.OrderNumber).FirstOrDefault(),
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
