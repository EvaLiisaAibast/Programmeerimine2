using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.TicketMessages
{
    public class SaveTicketMessageCommandHandler : IRequestHandler<SaveTicketMessageCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveTicketMessageCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveTicketMessageCommand request, CancellationToken cancellationToken)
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

            TicketMessage entity;

            if (request.Data.Id > 0)
            {
                entity = await _unitOfWork.TicketMessages.Query().FirstOrDefaultAsync(x => x.Id == request.Data.Id, cancellationToken);

                if (entity == null)
                {
                    return response.AddError("Kirjet ei leitud.");
                }
            }
            else
            {
                entity = new TicketMessage();
                _unitOfWork.TicketMessages.Add(entity);
            }

            entity.TicketId = request.Data.TicketId;
            entity.SenderType = request.Data.SenderType;
            entity.SenderId = request.Data.SenderId;
            entity.Content = request.Data.Content;
            entity.CreatedAt = request.Data.CreatedAt;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = entity.Id;

            return response;
        }
    }
}
