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

namespace KooliProjekt.Application.Features.ReviewImages
{
    public class ListReviewImagesQueryHandler : IRequestHandler<ListReviewImagesQuery, OperationResult<PagedResult<ReviewImageListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListReviewImagesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ReviewImageListItemDto>>> Handle(ListReviewImagesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ReviewImageListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ReviewImageListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ReviewImages.Query().AsNoTracking();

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
                query = query.Where(x => x.Url.Contains(search));
            }

            if (request.ReviewId.HasValue)
            {
                query = query.Where(x => x.ReviewId == request.ReviewId.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ReviewImageListItemDto
                {
                    Id = x.Id,
                    ReviewTitle = _unitOfWork.Reviews.Query().Where(t => t.Id == x.ReviewId).Select(t => t.Title).FirstOrDefault(),
                    Url = x.Url,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
