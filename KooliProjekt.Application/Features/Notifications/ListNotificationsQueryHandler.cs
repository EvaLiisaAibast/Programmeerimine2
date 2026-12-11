using System;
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

namespace KooliProjekt.Application.Features.Notifications
{
    public class ListNotificationsQueryHandler : IRequestHandler<ListNotificationsQuery, OperationResult<PagedResult<NotificationListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListNotificationsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<NotificationListItemDto>>> Handle(ListNotificationsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<NotificationListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<NotificationListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<NotificationListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Notifications.Query().AsNoTracking();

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
                query = query.Where(x => x.Title.Contains(search) || x.Message.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                query = query.Where(x => x.Type == request.Type);
            }

            if (request.CustomerId.HasValue)
            {
                query = query.Where(x => x.CustomerId == request.CustomerId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }

            if (request.UnreadOnly.HasValue)
            {
                query = query.Where(x => (x.ReadAt == DateTime.MinValue) == request.UnreadOnly.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new NotificationListItemDto
                {
                    Id = x.Id,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Type = x.Type,
                    Title = x.Title,
                    CreatedAt = x.CreatedAt,
                    ReadAt = x.ReadAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
