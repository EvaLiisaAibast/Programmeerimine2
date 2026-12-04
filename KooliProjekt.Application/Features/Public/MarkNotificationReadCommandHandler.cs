using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class MarkNotificationReadCommandHandler : IRequestHandler<MarkNotificationReadCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public MarkNotificationReadCommandHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<int>> Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            var notification = await _unitOfWork.Notifications.Query()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CustomerId == customer.Id, cancellationToken);

            if (notification == null)
            {
                return response.AddError("Teavitust ei leitud.");
            }

            notification.ReadAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = notification.Id;

            return response;
        }
    }
}
