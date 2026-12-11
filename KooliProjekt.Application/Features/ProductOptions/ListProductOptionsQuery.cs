using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ProductOptions
{
    /// <summary>
    /// Paging and filter parameters for the ProductOptions list.
    /// </summary>
    public class ListProductOptionsQuery : IRequest<OperationResult<PagedResult<ProductOptionListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Name.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ProductId.</summary>
        public int? ProductId { get; set; }
    }
}
