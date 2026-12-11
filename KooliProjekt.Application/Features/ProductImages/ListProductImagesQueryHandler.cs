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

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ProductImageListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ProductImages.Query().AsNoTracking();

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
                query = query.Where(x => x.Url.Contains(search) || x.AltText.Contains(search));
            }

            if (request.ProductId.HasValue)
            {
                query = query.Where(x => x.ProductId == request.ProductId.Value);
            }

            if (request.OnlyMain.HasValue)
            {
                query = query.Where(x => (x.IsMain) == request.OnlyMain.Value);
            }
            response.Value = await query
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
