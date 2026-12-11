using System;
using System.Collections.Generic;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    /// <summary>
    /// Return requests of the signed in user.
    /// </summary>
    public class ListMyReturnsQuery : IRequest<OperationResult<IList<MyReturnDto>>>
    {
        /// <summary>Exact match on the return status.</summary>
        public string Status { get; set; }

        /// <summary>Range filter on the creation date.</summary>
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
