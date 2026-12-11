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

namespace KooliProjekt.Application.Features.WarehouseTransferLines
{
    public class ListWarehouseTransferLinesQueryHandler : IRequestHandler<ListWarehouseTransferLinesQuery, OperationResult<PagedResult<WarehouseTransferLineListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListWarehouseTransferLinesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<WarehouseTransferLineListItemDto>>> Handle(ListWarehouseTransferLinesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<WarehouseTransferLineListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<WarehouseTransferLineListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<WarehouseTransferLineListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.WarehouseTransferLines.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.TransferId.HasValue)
            {
                query = query.Where(x => x.TransferId == request.TransferId.Value);
            }

            if (request.VariantId.HasValue)
            {
                query = query.Where(x => x.VariantId == request.VariantId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Quantity >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Quantity <= request.MaxAmount.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new WarehouseTransferLineListItemDto
                {
                    Id = x.Id,
                    TransferId = x.TransferId,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    Quantity = x.Quantity,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
