using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Warehouses
{
    /// <summary>
    /// Paging and filter parameters for the Warehouses list.
    /// </summary>
    public class ListWarehousesQuery : IRequest<OperationResult<PagedResult<WarehouseListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Name.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on AddressId.</summary>
        public int? AddressId { get; set; }
    }
}
