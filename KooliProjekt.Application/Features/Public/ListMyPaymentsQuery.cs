using System;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Payments and invoices of the signed in user.
    /// </summary>
    public class ListMyPaymentsQuery : IRequest<OperationResult<PagedResult<MyPaymentDto>>>
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        /// <summary>Exact match on the payment status.</summary>
        public string Status { get; set; }

        /// <summary>Exact match on the payment method.</summary>
        public string Method { get; set; }

        /// <summary>Range filter on the payment amount.</summary>
        public decimal? MinAmount { get; set; }

        public decimal? MaxAmount { get; set; }

        /// <summary>Range filter on the payment date.</summary>
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
