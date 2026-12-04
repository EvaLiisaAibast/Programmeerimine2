using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ReviewImages
{
    public class GetReviewImageQueryHandler : IRequestHandler<GetReviewImageQuery, OperationResult<ReviewImageDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetReviewImageQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ReviewImageDto>> Handle(GetReviewImageQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ReviewImageDto>();

            response.Value = await _unitOfWork.ReviewImages.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ReviewImageDto
                {
                    Id = x.Id,
                    ReviewId = x.ReviewId,
                    ReviewTitle = _unitOfWork.Reviews.Query().Where(t => t.Id == x.ReviewId).Select(t => t.Title).FirstOrDefault(),
                    Url = x.Url,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
