using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ReviewImages
{
    /// <summary>
    /// Paging and filter parameters for the ReviewImages list.
    /// </summary>
    public class ListReviewImagesQuery : IRequest<OperationResult<PagedResult<ReviewImageListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Url.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ReviewId.</summary>
        public int? ReviewId { get; set; }
    }
}
