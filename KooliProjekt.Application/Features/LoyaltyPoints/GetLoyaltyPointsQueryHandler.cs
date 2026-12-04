using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.LoyaltyPoints
{
    public class GetLoyaltyPointsQueryHandler : IRequestHandler<GetLoyaltyPointsQuery, OperationResult<LoyaltyPointsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetLoyaltyPointsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<LoyaltyPointsDto>> Handle(GetLoyaltyPointsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<LoyaltyPointsDto>();

            response.Value = await _unitOfWork.LoyaltyPoints.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new LoyaltyPointsDto
                {
                    Id = x.Id,
                    AccountId = x.AccountId,
                    Points = x.Points,
                    Reason = x.Reason,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
