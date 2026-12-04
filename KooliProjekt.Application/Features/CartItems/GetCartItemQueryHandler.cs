using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.CartItems
{
    public class GetCartItemQueryHandler : IRequestHandler<GetCartItemQuery, OperationResult<CartItemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCartItemQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<CartItemDto>> Handle(GetCartItemQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CartItemDto>();

            response.Value = await _unitOfWork.CartItems.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new CartItemDto
                {
                    Id = x.Id,
                    CartId = x.CartId,
                    VariantId = x.VariantId,
                    VariantCode = _unitOfWork.ProductVariants.Query().Where(t => t.Id == x.VariantId).Select(t => t.ProductCode).FirstOrDefault(),
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    Amount = x.Quantity * x.UnitPrice,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
