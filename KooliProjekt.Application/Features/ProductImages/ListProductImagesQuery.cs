using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ProductImages
{
    /// <summary>
    /// Paging and filter parameters for the ProductImages list.
    /// </summary>
    public class ListProductImagesQuery : IRequest<OperationResult<PagedResult<ProductImageListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Url, AltText.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }

        /// <summary>Special filter: x.IsMain.</summary>
        public bool? OnlyMain { get; set; }
    }
}
