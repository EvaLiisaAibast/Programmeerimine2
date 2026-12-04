using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class RequestReturnCommandHandler : IRequestHandler<RequestReturnCommand, OperationResult<int>>
    {
        private const string RequestedStatus = "Taotletud";

        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public RequestReturnCommandHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<int>> Handle(RequestReturnCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            var customer = await _currentCustomer.GetAsync(cancellationToken);

            if (customer == null)
            {
                return response.AddError(PublicMessages.CustomerNotFound);
            }

            var line = await (from orderLine in _unitOfWork.OrderLines.Query()
                              join order in _unitOfWork.Orders.Query() on orderLine.OrderId equals order.Id
                              where orderLine.Id == request.OrderLineId && order.CustomerId == customer.Id
                              select new
                              {
                                  orderLine.Id,
                                  orderLine.OrderId,
                                  orderLine.Quantity,
                                  order.Status,
                                  order.OrderNumber
                              })
                              .FirstOrDefaultAsync(cancellationToken);

            if (line == null)
            {
                return response.AddError("Tellimuse rida ei leitud.");
            }

            if (line.Status == "pending")
            {
                return response.AddError("Tellimust ei saa veel tagastada, sest see ei ole veel tasutud.");
            }

            var alreadyReturned = await (from returnLine in _unitOfWork.ReturnLines.Query()
                                         join returnRequest in _unitOfWork.ReturnRequests.Query() on returnLine.ReturnRequestId equals returnRequest.Id
                                         where returnRequest.OrderId == line.OrderId && returnLine.OrderLineId == line.Id
                                         select returnLine.Quantity)
                                         .SumAsync(cancellationToken);

            var availableToReturn = line.Quantity - alreadyReturned;

            if (request.Quantity > availableToReturn)
            {
                return response.AddError("Tagastada saab kuni " + availableToReturn + " tk.");
            }

            var returnRequestEntity = await _unitOfWork.ReturnRequests.Query()
                .Where(x => x.OrderId == line.OrderId && x.Status == RequestedStatus)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (returnRequestEntity == null)
            {
                returnRequestEntity = new ReturnRequest
                {
                    OrderId = line.OrderId,
                    Status = RequestedStatus,
                    Reason = request.Reason,
                    CreatedAt = DateTime.UtcNow
                };

                _unitOfWork.ReturnRequests.Add(returnRequestEntity);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            _unitOfWork.ReturnLines.Add(new ReturnLine
            {
                ReturnRequestId = returnRequestEntity.Id,
                OrderLineId = line.Id,
                Quantity = request.Quantity,
                Reason = request.Reason
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = returnRequestEntity.Id;

            return response;
        }
    }
}
