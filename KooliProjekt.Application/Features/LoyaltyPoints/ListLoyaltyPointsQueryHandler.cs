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

namespace KooliProjekt.Application.Features.LoyaltyPoints
{
    public class ListLoyaltyPointsQueryHandler : IRequestHandler<ListLoyaltyPointsQuery, OperationResult<PagedResult<LoyaltyPointsListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListLoyaltyPointsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<LoyaltyPointsListItemDto>>> Handle(ListLoyaltyPointsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<LoyaltyPointsListItemDto>>();

            response.Value = await _unitOfWork.LoyaltyPoints.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new LoyaltyPointsListItemDto
                {
                    Id = x.Id,
                    AccountId = x.AccountId,
                    Points = x.Points,
                    Reason = x.Reason,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
