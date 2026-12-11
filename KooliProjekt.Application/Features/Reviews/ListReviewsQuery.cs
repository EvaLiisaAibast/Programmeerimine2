using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Reviews
{
    /// <summary>
    /// Paging and filter parameters for the Reviews list.
    /// </summary>
    public class ListReviewsQuery : IRequest<OperationResult<PagedResult<ReviewListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Title, Content.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on CustomerId.</summary>
        public int? CustomerId { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }

        /// <summary>Range filter on Rating.</summary>
        public int? MinAmount { get; set; }
        public int? MaxAmount { get; set; }

        /// <summary>Range filter on CreatedAt.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
