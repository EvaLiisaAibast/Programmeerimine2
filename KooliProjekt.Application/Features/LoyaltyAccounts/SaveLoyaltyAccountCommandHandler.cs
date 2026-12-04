using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.LoyaltyAccounts
{
    public class SaveLoyaltyAccountCommandHandler : IRequestHandler<SaveLoyaltyAccountCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveLoyaltyAccountCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveLoyaltyAccountCommand request, CancellationToken cancellationToken)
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

            LoyaltyAccount entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.LoyaltyAccounts.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new LoyaltyAccount();
                _unitOfWork.LoyaltyAccounts.Add(entity);
            }

            entity.CustomerId = request.Data.CustomerId;
            entity.Balance = request.Data.Balance;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
