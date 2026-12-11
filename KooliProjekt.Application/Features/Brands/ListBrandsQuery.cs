using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Brands
{
    /// <summary>
    /// Paging and filter parameters for the Brands list.
    /// </summary>
    public class ListBrandsQuery : IRequest<OperationResult<PagedResult<BrandListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Name, Website.</summary>
        public string Search { get; set; }
    }
}
