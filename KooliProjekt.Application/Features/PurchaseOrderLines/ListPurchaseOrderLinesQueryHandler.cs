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

namespace KooliProjekt.Application.Features.PurchaseOrderLines
{
    public class ListPurchaseOrderLinesQueryHandler : IRequestHandler<ListPurchaseOrderLinesQuery, OperationResult<PagedResult<PurchaseOrderLineListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListPurchaseOrderLinesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<PurchaseOrderLineListItemDto>>> Handle(ListPurchaseOrderLinesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<PurchaseOrderLineListItemDto>>();

            response.Value = await _unitOfWork.PurchaseOrderLines.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new PurchaseOrderLineListItemDto
                {
                    Id = x.Id,
                    PurchaseOrderId = x.PurchaseOrderId,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    OrderedQuantity = x.OrderedQuantity,
                    ReceivedQuantity = x.ReceivedQuantity,
                    PurchasePrice = x.PurchasePrice,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
