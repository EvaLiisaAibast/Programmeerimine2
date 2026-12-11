using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ReturnRequests
{
    /// <summary>
    /// Paging and filter parameters for the ReturnRequests list.
    /// </summary>
    public class ListReturnRequestsQuery : IRequest<OperationResult<PagedResult<ReturnRequestListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Reason.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on OrderId.</summary>
        public int? OrderId { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
