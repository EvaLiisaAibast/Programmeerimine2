using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Categories
{
    /// <summary>
    /// Paging and filter parameters for the Categories list.
    /// </summary>
    public class ListCategoriesQuery : IRequest<OperationResult<PagedResult<CategoryListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Name, Description.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on ParentCategoryId.</summary>
        public int? ParentCategoryId { get; set; }
    }
}
