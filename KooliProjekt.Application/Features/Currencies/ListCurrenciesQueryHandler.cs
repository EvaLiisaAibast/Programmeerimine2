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

namespace KooliProjekt.Application.Features.Currencies
{
    public class ListCurrenciesQueryHandler : IRequestHandler<ListCurrenciesQuery, OperationResult<PagedResult<CurrencyListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCurrenciesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CurrencyListItemDto>>> Handle(ListCurrenciesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CurrencyListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<CurrencyListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Currencies.Query().AsNoTracking();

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
                query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search) || x.Symbol.Contains(search));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new CurrencyListItemDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    Symbol = x.Symbol,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
