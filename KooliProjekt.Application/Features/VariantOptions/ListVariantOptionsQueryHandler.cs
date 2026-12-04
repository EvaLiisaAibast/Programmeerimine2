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

            response.Value = await _unitOfWork.VariantOptions.Query()
                .AsNoTracking()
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
