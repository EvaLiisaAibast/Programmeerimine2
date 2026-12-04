using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Payments
{
    public class GetPaymentQueryHandler : IRequestHandler<GetPaymentQuery, OperationResult<PaymentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPaymentQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PaymentDto>> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PaymentDto>();

            response.Value = await _unitOfWork.Payments.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new PaymentDto
                {
                    Id = x.Id,
                    OrderId = x.OrderId,
                    OrderNumber = _unitOfWork.Orders.Query().Where(t => t.Id == x.OrderId).Select(t => t.OrderNumber).FirstOrDefault(),
                    Amount = x.Amount,
                    Method = x.Method,
                    Status = x.Status,
                    TransactionReference = x.TransactionReference,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
