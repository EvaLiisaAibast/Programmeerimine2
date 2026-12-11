using System;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Notifications of the signed in user.
    /// </summary>
    public class ListMyNotificationsQuery : IRequest<OperationResult<PagedResult<MyNotificationDto>>>
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        /// <summary>Special filter: returns only the notifications that are not read yet.</summary>
        public bool UnreadOnly { get; set; }

        /// <summary>Exact match on the notification type.</summary>
        public string Type { get; set; }

        /// <summary>Range filter on the creation date.</summary>
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
