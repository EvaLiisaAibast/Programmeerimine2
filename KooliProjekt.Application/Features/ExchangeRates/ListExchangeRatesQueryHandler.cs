using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ExchangeRates
{
    public class ListExchangeRatesQueryHandler : IRequestHandler<ListExchangeRatesQuery, OperationResult<PagedResult<ExchangeRateListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListExchangeRatesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ExchangeRateListItemDto>>> Handle(ListExchangeRatesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ExchangeRateListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<ExchangeRateListItemDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<ExchangeRateListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ExchangeRateListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ExchangeRates.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.FromCurrencyId.HasValue)
            {
                query = query.Where(x => x.FromCurrencyId == request.FromCurrencyId.Value);
            }

            if (request.ToCurrencyId.HasValue)
            {
                query = query.Where(x => x.ToCurrencyId == request.ToCurrencyId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Rate >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Rate <= request.MaxAmount.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.ValidFrom >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.ValidFrom < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ExchangeRateListItemDto
                {
                    Id = x.Id,
                    FromCurrencyCode = _unitOfWork.Currencies.Query().Where(t => t.Id == x.FromCurrencyId).Select(t => t.Code).FirstOrDefault(),
                    ToCurrencyCode = _unitOfWork.Currencies.Query().Where(t => t.Id == x.ToCurrencyId).Select(t => t.Code).FirstOrDefault(),
                    Rate = x.Rate,
                    ValidFrom = x.ValidFrom,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
