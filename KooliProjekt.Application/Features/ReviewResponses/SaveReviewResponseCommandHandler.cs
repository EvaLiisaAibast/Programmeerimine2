using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ReviewResponses
{
    public class SaveReviewResponseCommandHandler : IRequestHandler<SaveReviewResponseCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveReviewResponseCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveReviewResponseCommand request, CancellationToken cancellationToken)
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

            ReviewResponse entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.ReviewResponses.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new ReviewResponse();
                _unitOfWork.ReviewResponses.Add(entity);
            }

            entity.ReviewId = request.Data.ReviewId;
            entity.EmployeeId = request.Data.EmployeeId;
            entity.Content = request.Data.Content;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
