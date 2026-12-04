using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Campaigns
{
    public class SaveCampaignCommandHandler : IRequestHandler<SaveCampaignCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveCampaignCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveCampaignCommand request, CancellationToken cancellationToken)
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

            Campaign entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.Campaigns.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new Campaign();
                _unitOfWork.Campaigns.Add(entity);
            }

            entity.Name = request.Data.Name;
            entity.Description = request.Data.Description;
            entity.StartDate = request.Data.StartDate;
            entity.EndDate = request.Data.EndDate;
            entity.Status = request.Data.Status;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
