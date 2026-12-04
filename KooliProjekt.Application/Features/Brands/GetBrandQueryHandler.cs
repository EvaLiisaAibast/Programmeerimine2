using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Brands
{
    public class GetBrandQueryHandler : IRequestHandler<GetBrandQuery, OperationResult<BrandDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetBrandQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<BrandDto>> Handle(GetBrandQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<BrandDto>();

            // The repository returns the entity, the handler turns it into a DTO.
            var entity = await _unitOfWork.Brands.Get(request.Id, cancellationToken);

            if (entity == null)
            {
                return response;
            }

            response.Value = new BrandDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Website = entity.Website,
            };

            return response;
        }
    }
}
