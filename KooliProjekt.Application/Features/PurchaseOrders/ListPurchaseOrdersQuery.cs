using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.PurchaseOrders
{
    /// <summary>
    /// Paging and filter parameters for the PurchaseOrders list.
    /// </summary>
    public class ListPurchaseOrdersQuery : IRequest<OperationResult<PagedResult<PurchaseOrderListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on SupplierId.</summary>
        public int? SupplierId { get; set; }

        /// <summary>Exact match on WarehouseId.</summary>
        public int? WarehouseId { get; set; }

        /// <summary>Range filter on OrderedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
