using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.EmployeeRoles
{
    public class SaveEmployeeRoleCommandHandler : IRequestHandler<SaveEmployeeRoleCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveEmployeeRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveEmployeeRoleCommand request, CancellationToken cancellationToken)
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

            EmployeeRole entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.EmployeeRoles.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new EmployeeRole();
                _unitOfWork.EmployeeRoles.Add(entity);
            }

            entity.EmployeeId = request.Data.EmployeeId;
            entity.Role = request.Data.Role;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
