using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.LoyaltyPoints
{
    /// <summary>
    /// Paging and filter parameters for the LoyaltyPoints list.
    /// </summary>
    public class ListLoyaltyPointsQuery : IRequest<OperationResult<PagedResult<LoyaltyPointsListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on AccountId.</summary>
        public int? AccountId { get; set; }

        /// <summary>Range filter on Points.</summary>
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
