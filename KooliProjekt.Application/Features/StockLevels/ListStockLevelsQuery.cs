using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.StockLevels
{
    /// <summary>
    /// Paging and filter parameters for the StockLevels list.
    /// </summary>
    public class ListStockLevelsQuery : IRequest<OperationResult<PagedResult<StockLevelListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on WarehouseId.</summary>
        public int? WarehouseId { get; set; }

        /// <summary>Exact match on VariantId.</summary>
        public int? VariantId { get; set; }

        /// <summary>Range filter on Quantity.</summary>
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }

        /// <summary>Special filter: x.Quantity == 0.</summary>
        public bool? OnlyEmpty { get; set; }
    }
}
