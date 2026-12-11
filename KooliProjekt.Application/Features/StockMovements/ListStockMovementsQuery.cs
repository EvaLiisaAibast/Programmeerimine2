using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.StockMovements
{
    /// <summary>
    /// Paging and filter parameters for the StockMovements list.
    /// </summary>
    public class ListStockMovementsQuery : IRequest<OperationResult<PagedResult<StockMovementListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Type, Reason.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Type.</summary>
        public string Type { get; set; }

        /// <summary>Exact match on StockLevelId.</summary>
        public int? StockLevelId { get; set; }

        /// <summary>Range filter on Quantity.</summary>
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
