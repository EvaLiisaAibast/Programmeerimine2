using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ProductVariants
{
    public class SaveProductVariantCommandHandler : IRequestHandler<SaveProductVariantCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveProductVariantCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveProductVariantCommand request, CancellationToken cancellationToken)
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

            ProductVariant entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.ProductVariants.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new ProductVariant();
                _unitOfWork.ProductVariants.Add(entity);
            }

            entity.ProductId = request.Data.ProductId;
            entity.ProductCode = request.Data.ProductCode;
            entity.Barcode = request.Data.Barcode;
            entity.Price = request.Data.Price;
            entity.WeightKg = request.Data.WeightKg;
            entity.Status = request.Data.Status;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
