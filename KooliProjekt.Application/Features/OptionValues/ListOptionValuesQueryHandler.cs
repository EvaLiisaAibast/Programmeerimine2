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

namespace KooliProjekt.Application.Features.OptionValues
{
    public class ListOptionValuesQueryHandler : IRequestHandler<ListOptionValuesQuery, OperationResult<PagedResult<OptionValueListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListOptionValuesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<OptionValueListItemDto>>> Handle(ListOptionValuesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<OptionValueListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<OptionValueListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.OptionValues.Query().AsNoTracking();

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
                query = query.Where(x => x.Value.Contains(search));
            }

            if (request.ProductOptionId.HasValue)
            {
                query = query.Where(x => x.ProductOptionId == request.ProductOptionId.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new OptionValueListItemDto
                {
                    Id = x.Id,
                    ProductOptionName = _unitOfWork.ProductOptions.Query().Where(t => t.Id == x.ProductOptionId).Select(t => t.Name).FirstOrDefault(),
                    Value = x.Value,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
