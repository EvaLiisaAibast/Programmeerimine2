using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ProductVideos
{
    public class SaveProductVideoCommandHandler : IRequestHandler<SaveProductVideoCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveProductVideoCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveProductVideoCommand request, CancellationToken cancellationToken)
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

            ProductVideo entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.ProductVideos.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new ProductVideo();
                _unitOfWork.ProductVideos.Add(entity);
            }

            entity.ProductId = request.Data.ProductId;
            entity.Url = request.Data.Url;
            entity.Title = request.Data.Title;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
