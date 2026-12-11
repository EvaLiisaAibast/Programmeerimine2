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

namespace KooliProjekt.Application.Features.GoodsReceipts
{
    public class ListGoodsReceiptsQueryHandler : IRequestHandler<ListGoodsReceiptsQuery, OperationResult<PagedResult<GoodsReceiptListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListGoodsReceiptsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<GoodsReceiptListItemDto>>> Handle(ListGoodsReceiptsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<GoodsReceiptListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<GoodsReceiptListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<GoodsReceiptListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.GoodsReceipts.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.PurchaseOrderLineId.HasValue)
            {
                query = query.Where(x => x.PurchaseOrderLineId == request.PurchaseOrderLineId.Value);
            }

            if (request.EmployeeId.HasValue)
            {
                query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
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
                .Select(x => new GoodsReceiptListItemDto
                {
                    Id = x.Id,
                    PurchaseOrderLineId = x.PurchaseOrderLineId,
                    Quantity = x.Quantity,
                    CreatedAt = x.CreatedAt,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
