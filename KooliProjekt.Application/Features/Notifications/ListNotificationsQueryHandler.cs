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

            response.Value = await _unitOfWork.Notifications.Query()
                .AsNoTracking()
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
