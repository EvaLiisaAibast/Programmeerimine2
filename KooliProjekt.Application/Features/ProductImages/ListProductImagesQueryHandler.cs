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

namespace KooliProjekt.Application.Features.ProductImages
{
    public class ListProductImagesQueryHandler : IRequestHandler<ListProductImagesQuery, OperationResult<PagedResult<ProductImageListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProductImagesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProductImageListItemDto>>> Handle(ListProductImagesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProductImageListItemDto>>();

            response.Value = await _unitOfWork.ProductImages.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new ProductImageListItemDto
                {
                    Id = x.Id,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    Url = x.Url,
                    SortOrder = x.SortOrder,
                    IsMain = x.IsMain,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
