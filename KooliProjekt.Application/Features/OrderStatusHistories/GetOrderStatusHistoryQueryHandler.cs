using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.OrderStatusHistories
{
    public class GetOrderStatusHistoryQueryHandler : IRequestHandler<GetOrderStatusHistoryQuery, OperationResult<OrderStatusHistoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOrderStatusHistoryQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<OrderStatusHistoryDto>> Handle(GetOrderStatusHistoryQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<OrderStatusHistoryDto>();

            response.Value = await _unitOfWork.OrderStatusHistories.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new OrderStatusHistoryDto
                {
                    Id = x.Id,
                    OrderId = x.OrderId,
                    OrderNumber = _unitOfWork.Orders.Query().Where(t => t.Id == x.OrderId).Select(t => t.OrderNumber).FirstOrDefault(),
                    OldStatus = x.OldStatus,
                    NewStatus = x.NewStatus,
                    ModifiedAt = x.ModifiedAt,
                    ChangedBy = x.ChangedBy,
                    ChangedByName = _unitOfWork.Employees.Query().Where(t => t.Id == x.ChangedBy).Select(t => t.Name).FirstOrDefault(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
