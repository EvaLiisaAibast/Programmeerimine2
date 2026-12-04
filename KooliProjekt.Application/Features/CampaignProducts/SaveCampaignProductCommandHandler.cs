using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.CampaignProducts
{
    public class SaveCampaignProductCommandHandler : IRequestHandler<SaveCampaignProductCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveCampaignProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveCampaignProductCommand request, CancellationToken cancellationToken)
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

            CampaignProduct entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.CampaignProducts.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new CampaignProduct();
                _unitOfWork.CampaignProducts.Add(entity);
            }

            entity.CampaignId = request.Data.CampaignId;
            entity.ProductId = request.Data.ProductId;
            entity.DiscountPercent = request.Data.DiscountPercent;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
