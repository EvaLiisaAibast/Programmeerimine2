using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.TicketMessages
{
    public class ListTicketMessagesQueryHandler : IRequestHandler<ListTicketMessagesQuery, OperationResult<PagedResult<TicketMessageListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListTicketMessagesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<TicketMessageListItemDto>>> Handle(ListTicketMessagesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<TicketMessageListItemDto>>();

            response.Value = await _unitOfWork.TicketMessages.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new TicketMessageListItemDto
                {
                    Id = x.Id,
                    TicketSubject = _unitOfWork.SupportTickets.Query().Where(t => t.Id == x.TicketId).Select(t => t.Subject).FirstOrDefault(),
                    SenderType = x.SenderType,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
