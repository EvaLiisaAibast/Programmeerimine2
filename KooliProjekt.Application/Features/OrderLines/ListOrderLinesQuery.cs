using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderLines
{
    /// <summary>
    /// Paging and filter parameters for the OrderLines list.
    /// </summary>
    public class ListOrderLinesQuery : IRequest<OperationResult<PagedResult<OrderLineListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over ProductName, VariantCode.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on OrderId.</summary>
        public int? OrderId { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }

        /// <summary>Range filter on UnitPrice.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
