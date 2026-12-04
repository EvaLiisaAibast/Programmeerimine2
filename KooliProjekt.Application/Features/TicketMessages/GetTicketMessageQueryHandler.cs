using System.Linq;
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
    public class GetTicketMessageQueryHandler : IRequestHandler<GetTicketMessageQuery, OperationResult<TicketMessageDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTicketMessageQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<TicketMessageDto>> Handle(GetTicketMessageQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<TicketMessageDto>();

            response.Value = await _unitOfWork.TicketMessages.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new TicketMessageDto
                {
                    Id = x.Id,
                    TicketId = x.TicketId,
                    TicketSubject = _unitOfWork.SupportTickets.Query().Where(t => t.Id == x.TicketId).Select(t => t.Subject).FirstOrDefault(),
                    SenderType = x.SenderType,
                    SenderId = x.SenderId,
                    Content = x.Content,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
