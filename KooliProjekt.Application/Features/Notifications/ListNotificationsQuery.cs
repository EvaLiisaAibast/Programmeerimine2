using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Notifications
{
    /// <summary>
    /// Paging and filter parameters for the Notifications list.
    /// </summary>
    public class ListNotificationsQuery : IRequest<OperationResult<PagedResult<NotificationListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Title, Message.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Type.</summary>
        public string Type { get; set; }

        /// <summary>Exact match on CustomerId.</summary>
        public int? CustomerId { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        /// <summary>Special filter: x.ReadAt == DateTime.MinValue.</summary>
        public bool? UnreadOnly { get; set; }
    }
}
