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

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<WarehouseListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Warehouses.Query().AsNoTracking();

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
                query = query.Where(x => x.Name.Contains(search));
            }

            if (request.AddressId.HasValue)
            {
                query = query.Where(x => x.AddressId == request.AddressId.Value);
            }
            response.Value = await query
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
