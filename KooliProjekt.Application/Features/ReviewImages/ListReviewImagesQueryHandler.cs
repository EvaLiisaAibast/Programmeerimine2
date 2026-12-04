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

            response.Value = await _unitOfWork.ReviewImages.Query()
                .AsNoTracking()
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
