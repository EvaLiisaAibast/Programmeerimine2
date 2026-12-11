using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CustomerGroups
{
    /// <summary>
    /// Paging and filter parameters for the CustomerGroups list.
    /// </summary>
    public class ListCustomerGroupsQuery : IRequest<OperationResult<PagedResult<CustomerGroupListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over GroupName.</summary>
        public string Search { get; set; }

        /// <summary>Range filter on DiscountPercent.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
