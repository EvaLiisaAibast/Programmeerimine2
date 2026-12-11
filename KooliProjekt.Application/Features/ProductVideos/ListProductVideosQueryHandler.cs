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

namespace KooliProjekt.Application.Features.ProductVideos
{
    public class ListProductVideosQueryHandler : IRequestHandler<ListProductVideosQuery, OperationResult<PagedResult<ProductVideoListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProductVideosQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProductVideoListItemDto>>> Handle(ListProductVideosQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProductVideoListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ProductVideoListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ProductVideos.Query().AsNoTracking();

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
                query = query.Where(x => x.Title.Contains(search) || x.Url.Contains(search));
            }

            if (request.ProductId.HasValue)
            {
                query = query.Where(x => x.ProductId == request.ProductId.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ProductVideoListItemDto
                {
                    Id = x.Id,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    Title = x.Title,
                    Url = x.Url,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
