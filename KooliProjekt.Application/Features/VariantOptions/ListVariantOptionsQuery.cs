using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.VariantOptions
{
    /// <summary>
    /// Paging and filter parameters for the VariantOptions list.
    /// </summary>
    public class ListVariantOptionsQuery : IRequest<OperationResult<PagedResult<VariantOptionListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on VariantId.</summary>
        public int? VariantId { get; set; }

        /// <summary>Exact match on OptionValueId.</summary>
        public int? OptionValueId { get; set; }
    }
}
