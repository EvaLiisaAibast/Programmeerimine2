using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderStatusHistories
{
    /// <summary>
    /// Paging and filter parameters for the OrderStatusHistories list.
    /// </summary>
    public class ListOrderStatusHistoriesQuery : IRequest<OperationResult<PagedResult<OrderStatusHistoryListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over OldStatus, NewStatus.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on NewStatus.</summary>
        public string NewStatus { get; set; }

        /// <summary>Exact match on OrderId.</summary>
        public int? OrderId { get; set; }

        /// <summary>Range filter on ModifiedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
