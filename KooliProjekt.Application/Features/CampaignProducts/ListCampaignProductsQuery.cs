using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CampaignProducts
{
    /// <summary>
    /// Paging and filter parameters for the CampaignProducts list.
    /// </summary>
    public class ListCampaignProductsQuery : IRequest<OperationResult<PagedResult<CampaignProductListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on CampaignId.</summary>
        public int? CampaignId { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }

        /// <summary>Range filter on DiscountPercent.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
