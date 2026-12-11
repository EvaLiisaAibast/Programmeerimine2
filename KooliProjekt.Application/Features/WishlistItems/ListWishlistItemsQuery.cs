using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.WishlistItems
{
    /// <summary>
    /// Paging and filter parameters for the WishlistItems list.
    /// </summary>
    public class ListWishlistItemsQuery : IRequest<OperationResult<PagedResult<WishlistItemListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on WishlistId.</summary>
        public int? WishlistId { get; set; }

        /// <summary>Exact match on VariantId.</summary>
        public int? VariantId { get; set; }

        /// <summary>Range filter on AddedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
