using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Public product catalog. Only active products are returned.
    /// </summary>
    public class ListPublicProductsQuery : IRequest<OperationResult<PagedResult<PublicProductListItemDto>>>
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        /// <summary>Free text search over the product name.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on the category.</summary>
        public int CategoryId { get; set; }

        /// <summary>Range filter on the product price.</summary>
        public decimal? MinAmount { get; set; }

        public decimal? MaxAmount { get; set; }
    }
}
