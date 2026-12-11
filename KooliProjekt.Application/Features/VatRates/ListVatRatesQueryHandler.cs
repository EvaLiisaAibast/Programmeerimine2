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

namespace KooliProjekt.Application.Features.VatRates
{
    public class ListVatRatesQueryHandler : IRequestHandler<ListVatRatesQuery, OperationResult<PagedResult<VatRateListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListVatRatesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<VatRateListItemDto>>> Handle(ListVatRatesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<VatRateListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<VatRateListItemDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<VatRateListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<VatRateListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.VatRates.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Country.Contains(search));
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
                .Select(x => new VatRateListItemDto
                {
                    Id = x.Id,
                    Country = x.Country,
                    Rate = x.Rate,
                    ValidFrom = x.ValidFrom,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
