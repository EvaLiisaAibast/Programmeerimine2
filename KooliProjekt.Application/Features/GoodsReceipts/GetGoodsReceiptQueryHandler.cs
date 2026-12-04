using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.GoodsReceipts
{
    public class GetGoodsReceiptQueryHandler : IRequestHandler<GetGoodsReceiptQuery, OperationResult<GoodsReceiptDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetGoodsReceiptQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<GoodsReceiptDto>> Handle(GetGoodsReceiptQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<GoodsReceiptDto>();

            response.Value = await _unitOfWork.GoodsReceipts.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new GoodsReceiptDto
                {
                    Id = x.Id,
                    PurchaseOrderLineId = x.PurchaseOrderLineId,
                    Quantity = x.Quantity,
                    CreatedAt = x.CreatedAt,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = _unitOfWork.Employees.Query().Where(t => t.Id == x.EmployeeId).Select(t => t.Name).FirstOrDefault(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
