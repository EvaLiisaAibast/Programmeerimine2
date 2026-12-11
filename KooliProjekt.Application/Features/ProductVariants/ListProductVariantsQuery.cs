using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ProductVariants
{
    /// <summary>
    /// Paging and filter parameters for the ProductVariants list.
    /// </summary>
    public class ListProductVariantsQuery : IRequest<OperationResult<PagedResult<ProductVariantListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over ProductCode, Barcode.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }

        /// <summary>Range filter on Price.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
