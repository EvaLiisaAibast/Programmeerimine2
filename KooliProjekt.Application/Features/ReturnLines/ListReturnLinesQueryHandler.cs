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

namespace KooliProjekt.Application.Features.ReturnLines
{
    public class ListReturnLinesQueryHandler : IRequestHandler<ListReturnLinesQuery, OperationResult<PagedResult<ReturnLineListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListReturnLinesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ReturnLineListItemDto>>> Handle(ListReturnLinesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ReturnLineListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ReturnLineListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ReturnLines.Query().AsNoTracking();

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
                query = query.Where(x => x.Reason.Contains(search));
            }

            if (request.ReturnRequestId.HasValue)
            {
                query = query.Where(x => x.ReturnRequestId == request.ReturnRequestId.Value);
            }

            if (request.OrderLineId.HasValue)
            {
                query = query.Where(x => x.OrderLineId == request.OrderLineId.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ReturnLineListItemDto
                {
                    Id = x.Id,
                    ReturnRequestId = x.ReturnRequestId,
                    OrderLineId = x.OrderLineId,
                    Quantity = x.Quantity,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
