using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ShipmentTrackings
{
    /// <summary>
    /// Paging and filter parameters for the ShipmentTrackings list.
    /// </summary>
    public class ListShipmentTrackingsQuery : IRequest<OperationResult<PagedResult<ShipmentTrackingListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Status, Location.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on ShipmentId.</summary>
        public int? ShipmentId { get; set; }

        /// <summary>Range filter on Timestamp.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
