using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.VatRates
{
    public class GetVatRateQueryHandler : IRequestHandler<GetVatRateQuery, OperationResult<VatRateDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetVatRateQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<VatRateDto>> Handle(GetVatRateQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<VatRateDto>();

            response.Value = await _unitOfWork.VatRates.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new VatRateDto
                {
                    Id = x.Id,
                    Country = x.Country,
                    Rate = x.Rate,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
