using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.LoyaltyPoints
{
    public class SaveLoyaltyPointsCommandHandler : IRequestHandler<SaveLoyaltyPointsCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveLoyaltyPointsCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveLoyaltyPointsCommand request, CancellationToken cancellationToken)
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

            KooliProjekt.Application.Data.LoyaltyPoints entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.LoyaltyPoints.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new KooliProjekt.Application.Data.LoyaltyPoints();
                _unitOfWork.LoyaltyPoints.Add(entity);
            }

            entity.AccountId = request.Data.AccountId;
            entity.Points = request.Data.Points;
            entity.Reason = request.Data.Reason;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
