using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ReviewResponses
{
    public class GetReviewResponseQueryHandler : IRequestHandler<GetReviewResponseQuery, OperationResult<ReviewResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetReviewResponseQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ReviewResponseDto>> Handle(GetReviewResponseQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ReviewResponseDto>();

            response.Value = await _unitOfWork.ReviewResponses.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ReviewResponseDto
                {
                    Id = x.Id,
                    ReviewId = x.ReviewId,
                    ReviewTitle = _unitOfWork.Reviews.Query().Where(t => t.Id == x.ReviewId).Select(t => t.Title).FirstOrDefault(),
                    EmployeeId = x.EmployeeId,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                    Content = x.Content,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
