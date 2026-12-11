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

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<LoyaltyPointsListItemDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<LoyaltyPointsListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<LoyaltyPointsListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.LoyaltyPoints.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.AccountId.HasValue)
            {
                query = query.Where(x => x.AccountId == request.AccountId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Points >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Points <= request.MaxAmount.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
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
