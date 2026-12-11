using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.SupportTickets
{
    /// <summary>
    /// Paging and filter parameters for the SupportTickets list.
    /// </summary>
    public class ListSupportTicketsQuery : IRequest<OperationResult<PagedResult<SupportTicketListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Subject.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on CustomerId.</summary>
        public int? CustomerId { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        /// <summary>Special filter: x.ClosedAt == DateTime.MinValue.</summary>
        public bool? OnlyOpen { get; set; }
    }
}
