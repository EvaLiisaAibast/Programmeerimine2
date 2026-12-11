using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.PurchaseOrderLines
{
    /// <summary>
    /// Paging and filter parameters for the PurchaseOrderLines list.
    /// </summary>
    public class ListPurchaseOrderLinesQuery : IRequest<OperationResult<PagedResult<PurchaseOrderLineListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on PurchaseOrderId.</summary>
        public int? PurchaseOrderId { get; set; }

        /// <summary>Exact match on VariantId.</summary>
        public int? VariantId { get; set; }

        /// <summary>Range filter on PurchasePrice.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
