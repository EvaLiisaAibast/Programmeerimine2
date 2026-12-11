using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.AuditLogs
{
    /// <summary>
    /// Paging and filter parameters for the AuditLogs list.
    /// </summary>
    public class ListAuditLogsQuery : IRequest<OperationResult<PagedResult<AuditLogListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over ObjectType, Action, IpAddress.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Action.</summary>
        public string Action { get; set; }

        /// <summary>Exact match on EmployeeId.</summary>
        public int? EmployeeId { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
