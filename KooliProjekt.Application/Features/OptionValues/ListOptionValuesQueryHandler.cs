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

            response.Value = await _unitOfWork.OptionValues.Query()
                .AsNoTracking()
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
