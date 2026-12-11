using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OptionValues
{
    /// <summary>
    /// Paging and filter parameters for the OptionValues list.
    /// </summary>
    public class ListOptionValuesQuery : IRequest<OperationResult<PagedResult<OptionValueListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Value.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ProductOptionId.</summary>
        public int? ProductOptionId { get; set; }
    }
}
