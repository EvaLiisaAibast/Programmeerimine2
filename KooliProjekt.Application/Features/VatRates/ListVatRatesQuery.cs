using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.VatRates
{
    /// <summary>
    /// Paging and filter parameters for the VatRates list.
    /// </summary>
    public class ListVatRatesQuery : IRequest<OperationResult<PagedResult<VatRateListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Country.</summary>
        public string Search { get; set; }

        /// <summary>Range filter on Rate.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }

        /// <summary>Range filter on ValidFrom.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
