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

namespace KooliProjekt.Application.Features.ReviewResponses
{
    public class ListReviewResponsesQueryHandler : IRequestHandler<ListReviewResponsesQuery, OperationResult<PagedResult<ReviewResponseListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListReviewResponsesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ReviewResponseListItemDto>>> Handle(ListReviewResponsesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ReviewResponseListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<ReviewResponseListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ReviewResponseListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ReviewResponses.Query().AsNoTracking();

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
                query = query.Where(x => x.Content.Contains(search));
            }

            if (request.ReviewId.HasValue)
            {
                query = query.Where(x => x.ReviewId == request.ReviewId.Value);
            }

            if (request.EmployeeId.HasValue)
            {
                query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ReviewResponseListItemDto
                {
                    Id = x.Id,
                    ReviewTitle = _unitOfWork.Reviews.Query().Where(t => t.Id == x.ReviewId).Select(t => t.Title).FirstOrDefault(),
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
