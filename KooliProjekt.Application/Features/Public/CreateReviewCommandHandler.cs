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
    public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentCustomer _currentCustomer;

        public CreateReviewCommandHandler(IUnitOfWork unitOfWork, CurrentCustomer currentCustomer)
        {
            _unitOfWork = unitOfWork;
            _currentCustomer = currentCustomer;
        }

        public async Task<OperationResult<int>> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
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
                                  orderLine.ProductId,
                                  order.Status
                              })
                              .FirstOrDefaultAsync(cancellationToken);

            if (line == null)
            {
                return response.AddError("Tellimuse rida ei leitud.");
            }

            if (line.Status != "delivered")
            {
                return response.AddError("Arvustada saab ainult kättesaadud tellimust.");
            }

            var alreadyReviewed = await _unitOfWork.Reviews.Query()
                .AnyAsync(x => x.OrderLineId == line.Id, cancellationToken);

            if (alreadyReviewed)
            {
                return response.AddError("Seda ostu saab arvustada ainult üks kord.");
            }

            var review = new Review
            {
                CustomerId = customer.Id,
                ProductId = line.ProductId,
                OrderLineId = line.Id,
                Rating = request.Rating,
                Title = request.Title.Trim(),
                Content = request.Content.Trim(),
                CreatedAt = DateTime.UtcNow,
                Status = "Ootel"
            };

            _unitOfWork.Reviews.Add(review);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = review.Id;

            return response;
        }
    }
}
