using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Suppliers
{
    public class SaveSupplierCommandHandler : IRequestHandler<SaveSupplierCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveSupplierCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveSupplierCommand request, CancellationToken cancellationToken)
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

            Supplier entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.Suppliers.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new Supplier();
                _unitOfWork.Suppliers.Add(entity);
            }

            entity.Name = request.Data.Name;
            entity.ContactEmail = request.Data.ContactEmail;
            entity.Phone = request.Data.Phone;
            entity.ContractReference = request.Data.ContractReference;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
