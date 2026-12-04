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

            response.Value = await _unitOfWork.WarehouseTransfers.Query()
                .AsNoTracking()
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
