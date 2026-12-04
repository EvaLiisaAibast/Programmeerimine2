using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Reviews
{
    public class GetReviewQueryHandler : IRequestHandler<GetReviewQuery, OperationResult<ReviewDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetReviewQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ReviewDto>> Handle(GetReviewQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ReviewDto>();

            response.Value = await _unitOfWork.Reviews.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ReviewDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    ProductId = x.ProductId,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    OrderLineId = x.OrderLineId,
                    Rating = x.Rating,
                    Title = x.Title,
                    Content = x.Content,
                    CreatedAt = x.CreatedAt,
                    Status = x.Status,
                    Responses = _unitOfWork.ReviewResponses.Query()
                        .Where(c => c.ReviewId == x.Id)
                        .OrderBy(c => c.Id)
                        .Select(c => new ReviewResponseDto
                        {
                            Id = c.Id,
                            ReviewId = c.ReviewId,
                            ReviewTitle = _unitOfWork.Reviews.Query().Where(t => t.Id == c.ReviewId).Select(t => t.Title).FirstOrDefault(),
                            EmployeeId = c.EmployeeId,
                            EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == c.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                            Content = c.Content,
                            CreatedAt = c.CreatedAt,
                        })
                        .ToList(),
                    Images = _unitOfWork.ReviewImages.Query()
                        .Where(c => c.ReviewId == x.Id)
                        .OrderBy(c => c.Id)
                        .Select(c => new ReviewImageDto
                        {
                            Id = c.Id,
                            ReviewId = c.ReviewId,
                            ReviewTitle = _unitOfWork.Reviews.Query().Where(t => t.Id == c.ReviewId).Select(t => t.Title).FirstOrDefault(),
                            Url = c.Url,
                        })
                        .ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
