using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    /// <summary>
    /// Paging and filter parameters for the Orders list.
    /// </summary>
    public class ListOrdersQuery : IRequest<OperationResult<PagedResult<OrderListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on CustomerId.</summary>
        public int? CustomerId { get; set; }

        /// <summary>Range filter on Amount.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }

        /// <summary>Range filter on OrderDate.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        /// <summary>Special filter: x.PaidAt == null.</summary>
        public bool? OnlyUnpaid { get; set; }
    }
}
