using System;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Order history of the signed in user.
    /// </summary>
    public class ListMyOrdersQuery : IRequest<OperationResult<PagedResult<MyOrderListItemDto>>>
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        /// <summary>Exact match on the order status.</summary>
        public string Status { get; set; }

        /// <summary>Range filter on the order amount.</summary>
        public decimal? MinAmount { get; set; }

        public decimal? MaxAmount { get; set; }

        /// <summary>Range filter on the order date.</summary>
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
