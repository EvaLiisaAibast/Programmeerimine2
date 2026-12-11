using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.WarehouseTransferLines
{
    /// <summary>
    /// Paging and filter parameters for the WarehouseTransferLines list.
    /// </summary>
    public class ListWarehouseTransferLinesQuery : IRequest<OperationResult<PagedResult<WarehouseTransferLineListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on TransferId.</summary>
        public int? TransferId { get; set; }

        /// <summary>Exact match on VariantId.</summary>
        public int? VariantId { get; set; }

        /// <summary>Range filter on Quantity.</summary>
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }
    }
}
