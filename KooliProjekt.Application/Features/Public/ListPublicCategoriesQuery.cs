using System.Collections.Generic;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Public category tree with the number of active products in each category.
    /// </summary>
    public class ListPublicCategoriesQuery : IRequest<OperationResult<IList<PublicCategoryDto>>>
    {
        /// <summary>Free text search over the category name.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on the parent category.</summary>
        public int? ParentCategoryId { get; set; }

        /// <summary>Special filter: returns only categories that have at least one active product.</summary>
        public bool? OnlyWithProducts { get; set; }
    }
}
