using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.PriceHistories
{
    public class GetPriceHistoryQueryHandler : IRequestHandler<GetPriceHistoryQuery, OperationResult<PriceHistoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPriceHistoryQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PriceHistoryDto>> Handle(GetPriceHistoryQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PriceHistoryDto>();

            response.Value = await _unitOfWork.PriceHistories.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new PriceHistoryDto
                {
                    Id = x.Id,
                    VariantId = x.VariantId,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    CurrentPrice = x.CurrentPrice,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
