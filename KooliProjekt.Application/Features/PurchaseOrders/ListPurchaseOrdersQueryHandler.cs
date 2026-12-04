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

namespace KooliProjekt.Application.Features.PurchaseOrders
{
    public class ListPurchaseOrdersQueryHandler : IRequestHandler<ListPurchaseOrdersQuery, OperationResult<PagedResult<PurchaseOrderListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListPurchaseOrdersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<PurchaseOrderListItemDto>>> Handle(ListPurchaseOrdersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<PurchaseOrderListItemDto>>();

            response.Value = await _unitOfWork.PurchaseOrders.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new PurchaseOrderListItemDto
                {
                    Id = x.Id,
                    SupplierName = _unitOfWork.Suppliers.Query().Where(t => t.Id == x.SupplierId).Select(t => t.Name).FirstOrDefault(),
                    OrderedAt = x.OrderedAt,
                    ExpectedAt = x.ExpectedAt,
                    Status = x.Status,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
