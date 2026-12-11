using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.ExchangeRates
{
    /// <summary>
    /// Paging and filter parameters for the ExchangeRates list.
    /// </summary>
    public class ListExchangeRatesQuery : IRequest<OperationResult<PagedResult<ExchangeRateListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Exact match on FromCurrencyId.</summary>
        public int? FromCurrencyId { get; set; }

        /// <summary>Exact match on ToCurrencyId.</summary>
        public int? ToCurrencyId { get; set; }

        /// <summary>Range filter on Rate.</summary>
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }

        /// <summary>Range filter on ValidFrom.</summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
