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

namespace KooliProjekt.Application.Features.VariantOptions
{
    public class ListVariantOptionsQueryHandler : IRequestHandler<ListVariantOptionsQuery, OperationResult<PagedResult<VariantOptionListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListVariantOptionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<VariantOptionListItemDto>>> Handle(ListVariantOptionsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<VariantOptionListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<VariantOptionListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.VariantOptions.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.VariantId.HasValue)
            {
                query = query.Where(x => x.VariantId == request.VariantId.Value);
            }

            if (request.OptionValueId.HasValue)
            {
                query = query.Where(x => x.OptionValueId == request.OptionValueId.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new VariantOptionListItemDto
                {
                    Id = x.Id,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    OptionValueName = _unitOfWork.OptionValues.Query().Where(t => t.Id == x.OptionValueId).Select(t => t.Value).FirstOrDefault(),
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
