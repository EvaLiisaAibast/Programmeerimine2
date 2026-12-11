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

namespace KooliProjekt.Application.Features.WarehouseTransfers
{
    public class ListWarehouseTransfersQueryHandler : IRequestHandler<ListWarehouseTransfersQuery, OperationResult<PagedResult<WarehouseTransferListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListWarehouseTransfersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<WarehouseTransferListItemDto>>> Handle(ListWarehouseTransfersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<WarehouseTransferListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<WarehouseTransferListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<WarehouseTransferListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.WarehouseTransfers.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.FromWarehouseId.HasValue)
            {
                query = query.Where(x => x.FromWarehouseId == request.FromWarehouseId.Value);
            }

            if (request.ToWarehouseId.HasValue)
            {
                query = query.Where(x => x.ToWarehouseId == request.ToWarehouseId.Value);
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
                .Select(x => new WarehouseTransferListItemDto
                {
                    Id = x.Id,
                    FromWarehouseName = _unitOfWork.Warehouses.Query().Where(t => t.Id == x.FromWarehouseId).Select(t => t.Name).FirstOrDefault(),
                    ToWarehouseName = _unitOfWork.Warehouses.Query().Where(t => t.Id == x.ToWarehouseId).Select(t => t.Name).FirstOrDefault(),
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
