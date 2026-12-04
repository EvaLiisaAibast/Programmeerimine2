using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Suppliers
{
    public class GetSupplierQueryHandler : IRequestHandler<GetSupplierQuery, OperationResult<SupplierDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetSupplierQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<SupplierDto>> Handle(GetSupplierQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<SupplierDto>();

            response.Value = await _unitOfWork.Suppliers.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new SupplierDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    ContactEmail = x.ContactEmail,
                    Phone = x.Phone,
                    ContractReference = x.ContractReference,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
