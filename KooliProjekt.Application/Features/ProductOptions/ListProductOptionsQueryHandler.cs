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

namespace KooliProjekt.Application.Features.ProductOptions
{
    public class ListProductOptionsQueryHandler : IRequestHandler<ListProductOptionsQuery, OperationResult<PagedResult<ProductOptionListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProductOptionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProductOptionListItemDto>>> Handle(ListProductOptionsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProductOptionListItemDto>>();

            response.Value = await _unitOfWork.ProductOptions.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new ProductOptionListItemDto
                {
                    Id = x.Id,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    Name = x.Name,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
