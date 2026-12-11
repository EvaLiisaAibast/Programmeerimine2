using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class ListMyNotificationsQueryHandler : IRequestHandler<ListMyNotificationsQuery, OperationResult<PagedResult<MyNotificationDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public ListMyNotificationsQueryHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<PagedResult<MyNotificationDto>>> Handle(ListMyNotificationsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<MyNotificationDto>>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<MyNotificationDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Notifications.Query()
                .AsNoTracking()
                .Where(x => x.CustomerId == customer.Id);

            if (request.UnreadOnly)
            {
                query = query.Where(x => x.ReadAt == DateTime.MinValue);
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                query = query.Where(x => x.Type == request.Type);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }

            var page = await query
                .OrderByDescending(x => x.CreatedAt)
                .GetPagedAsync(request.Page, request.PageSize);

            response.Value = new PagedResult<MyNotificationDto>
            {
                CurrentPage = page.CurrentPage,
                PageCount = page.PageCount,
                PageSize = page.PageSize,
                RowCount = page.RowCount,
                Results = page.Results
                    .Select(x => new MyNotificationDto
                    {
                        Id = x.Id,
                        Type = x.Type,
                        Title = x.Title,
                        Message = x.Message,
                        CreatedAt = x.CreatedAt,
                        IsRead = x.ReadAt != DateTime.MinValue,
                        ReadAt = x.ReadAt == DateTime.MinValue ? (DateTime?)null : x.ReadAt
                    })
                    .ToList()
            };

            return response;
        }
    }
}
