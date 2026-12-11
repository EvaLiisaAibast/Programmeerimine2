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

namespace KooliProjekt.Application.Features.GiftCards
{
    public class ListGiftCardsQueryHandler : IRequestHandler<ListGiftCardsQuery, OperationResult<PagedResult<GiftCardListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListGiftCardsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<GiftCardListItemDto>>> Handle(ListGiftCardsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<GiftCardListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<GiftCardListItemDto>.Empty();
                return response;
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<GiftCardListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<GiftCardListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.GiftCards.Query().AsNoTracking();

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
                query = query.Where(x => x.Code.Contains(search));
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Balance >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Balance <= request.MaxAmount.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.ExpiryDate >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.ExpiryDate < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new GiftCardListItemDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    InitialAmount = x.InitialAmount,
                    Balance = x.Balance,
                    ExpiryDate = x.ExpiryDate,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
