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

namespace KooliProjekt.Application.Features.Addresses
{
    public class ListAddressesQueryHandler : IRequestHandler<ListAddressesQuery, OperationResult<PagedResult<AddressListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListAddressesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<AddressListItemDto>>> Handle(ListAddressesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<AddressListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<AddressListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Addresses.Query().AsNoTracking();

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
                query = query.Where(x => x.Country.Contains(search) || x.City.Contains(search) || x.Street.Contains(search) || x.PostalCode.Contains(search));
            }

            if (request.CustomerId.HasValue)
            {
                query = query.Where(x => x.CustomerId == request.CustomerId.Value);
            }

            if (request.IsDefault.HasValue)
            {
                query = query.Where(x => (x.IsDefault) == request.IsDefault.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new AddressListItemDto
                {
                    Id = x.Id,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Street = x.Street,
                    HouseNumber = x.HouseNumber,
                    City = x.City,
                    PostalCode = x.PostalCode,
                    IsDefault = x.IsDefault,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
