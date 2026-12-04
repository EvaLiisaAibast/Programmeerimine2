using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ShoppingCarts
{
    public class SaveShoppingCartCommandHandler : IRequestHandler<SaveShoppingCartCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveShoppingCartCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveShoppingCartCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            if (request.Data == null)
            {
                return response.AddError("Andmed puuduvad.");
            }

            if (request.Data.Id < 0)
            {
                return response.AddError("Id ei tohi olla negatiivne.");
            }

            ShoppingCart entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.ShoppingCarts.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new ShoppingCart();
                _unitOfWork.ShoppingCarts.Add(entity);
            }

            entity.CustomerId = request.Data.CustomerId;
            entity.CreatedAt = request.Data.CreatedAt;
            entity.UpdatedAt = request.Data.UpdatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
