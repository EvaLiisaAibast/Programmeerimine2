using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Addresses
{
    public class GetAddressQueryHandler : IRequestHandler<GetAddressQuery, OperationResult<AddressDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAddressQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<AddressDto>> Handle(GetAddressQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<AddressDto>();

            response.Value = await _unitOfWork.Addresses.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new AddressDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Country = x.Country,
                    City = x.City,
                    PostalCode = x.PostalCode,
                    Street = x.Street,
                    HouseNumber = x.HouseNumber,
                    Apartment = x.Apartment,
                    IsDefault = x.IsDefault,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
