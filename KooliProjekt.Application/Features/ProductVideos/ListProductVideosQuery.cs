using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ProductVideos
{
    /// <summary>
    /// Paging and filter parameters for the ProductVideos list.
    /// </summary>
    public class ListProductVideosQuery : IRequest<OperationResult<PagedResult<ProductVideoListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Title, Url.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }
    }
}
