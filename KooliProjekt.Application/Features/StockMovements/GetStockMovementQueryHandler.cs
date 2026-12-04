using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.StockMovements
{
    public class GetStockMovementQueryHandler : IRequestHandler<GetStockMovementQuery, OperationResult<StockMovementDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetStockMovementQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<StockMovementDto>> Handle(GetStockMovementQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<StockMovementDto>();

            response.Value = await _unitOfWork.StockMovements.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new StockMovementDto
                {
                    Id = x.Id,
                    StockLevelId = x.StockLevelId,
                    Type = x.Type,
                    Quantity = x.Quantity,
                    Reason = x.Reason,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
