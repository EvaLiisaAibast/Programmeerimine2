using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.WarehouseTransfers
{
    /// <summary>
    /// Paging and filter parameters for the WarehouseTransfers list.
    /// </summary>
    public class ListWarehouseTransfersQuery : IRequest<OperationResult<PagedResult<WarehouseTransferListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on FromWarehouseId.</summary>
        public int? FromWarehouseId { get; set; }

        /// <summary>Exact match on ToWarehouseId.</summary>
        public int? ToWarehouseId { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
