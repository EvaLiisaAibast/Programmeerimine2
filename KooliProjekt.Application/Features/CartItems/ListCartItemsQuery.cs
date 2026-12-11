using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CartItems
{
    /// <summary>
    /// Paging and filter parameters for the CartItems list.
    /// </summary>
    public class ListCartItemsQuery : IRequest<OperationResult<PagedResult<CartItemListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on CartId.</summary>
        public int? CartId { get; set; }

        /// <summary>Range filter on UnitPrice.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
