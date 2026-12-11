using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Coupons
{
    /// <summary>
    /// Paging and filter parameters for the Coupons list.
    /// </summary>
    public class ListCouponsQuery : IRequest<OperationResult<PagedResult<CouponListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Code.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on CampaignId.</summary>
        public int? CampaignId { get; set; }

        /// <summary>Range filter on MinimumOrderAmount.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
