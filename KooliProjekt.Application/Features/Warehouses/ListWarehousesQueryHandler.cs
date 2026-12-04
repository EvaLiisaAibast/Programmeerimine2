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

namespace KooliProjekt.Application.Features.Warehouses
{
    public class ListWarehousesQueryHandler : IRequestHandler<ListWarehousesQuery, OperationResult<PagedResult<WarehouseListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListWarehousesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<WarehouseListItemDto>>> Handle(ListWarehousesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<WarehouseListItemDto>>();

            response.Value = await _unitOfWork.Warehouses.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new WarehouseListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    AddressName = _unitOfWork.Addresses.Query().Where(t => t.Id == x.AddressId).Select(t => t.Street + " " + t.HouseNumber + ", " + t.City).FirstOrDefault(),
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
