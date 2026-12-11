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

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<PurchaseOrderLineListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<PurchaseOrderLineListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.PurchaseOrderLines.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.PurchaseOrderId.HasValue)
            {
                query = query.Where(x => x.PurchaseOrderId == request.PurchaseOrderId.Value);
            }

            if (request.VariantId.HasValue)
            {
                query = query.Where(x => x.VariantId == request.VariantId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.PurchasePrice >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.PurchasePrice <= request.MaxAmount.Value);
            }
            response.Value = await query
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
