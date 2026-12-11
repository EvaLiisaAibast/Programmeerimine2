using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ReturnLines
{
    /// <summary>
    /// Paging and filter parameters for the ReturnLines list.
    /// </summary>
    public class ListReturnLinesQuery : IRequest<OperationResult<PagedResult<ReturnLineListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Reason.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ReturnRequestId.</summary>
        public int? ReturnRequestId { get; set; }

        /// <summary>Exact match on OrderLineId.</summary>
        public int? OrderLineId { get; set; }
    }
}
