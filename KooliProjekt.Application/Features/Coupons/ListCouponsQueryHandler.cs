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

namespace KooliProjekt.Application.Features.Coupons
{
    public class ListCouponsQueryHandler : IRequestHandler<ListCouponsQuery, OperationResult<PagedResult<CouponListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCouponsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CouponListItemDto>>> Handle(ListCouponsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CouponListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<CouponListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<CouponListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Coupons.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Code.Contains(search));
            }

            if (request.CampaignId.HasValue)
            {
                query = query.Where(x => x.CampaignId == request.CampaignId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.MinimumOrderAmount >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.MinimumOrderAmount <= request.MaxAmount.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new CouponListItemDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    CampaignName = _unitOfWork.Campaigns.Query().Where(t => t.Id == x.CampaignId).Select(t => t.Name).FirstOrDefault(),
                    UsedCount = x.UsedCount,
                    UsageLimit = x.UsageLimit,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
