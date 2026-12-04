using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Carriers
{
    public class GetCarrierQueryHandler : IRequestHandler<GetCarrierQuery, OperationResult<CarrierDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCarrierQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<CarrierDto>> Handle(GetCarrierQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CarrierDto>();

            response.Value = await _unitOfWork.Carriers.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new CarrierDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Website = x.Website,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
