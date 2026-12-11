using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.TicketMessages
{
    /// <summary>
    /// Paging and filter parameters for the TicketMessages list.
    /// </summary>
    public class ListTicketMessagesQuery : IRequest<OperationResult<PagedResult<TicketMessageListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Content.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on SenderType.</summary>
        public string SenderType { get; set; }

        /// <summary>Exact match on TicketId.</summary>
        public int? TicketId { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
