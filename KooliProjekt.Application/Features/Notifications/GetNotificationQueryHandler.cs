using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Notifications
{
    public class GetNotificationQueryHandler : IRequestHandler<GetNotificationQuery, OperationResult<NotificationDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetNotificationQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<NotificationDto>> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<NotificationDto>();

            response.Value = await _unitOfWork.Notifications.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new NotificationDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Type = x.Type,
                    Title = x.Title,
                    Message = x.Message,
                    CreatedAt = x.CreatedAt,
                    ReadAt = x.ReadAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
