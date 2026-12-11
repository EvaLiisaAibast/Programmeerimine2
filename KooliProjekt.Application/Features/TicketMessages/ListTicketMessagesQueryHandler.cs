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

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<TicketMessageListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<TicketMessageListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.TicketMessages.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Content.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.SenderType))
            {
                query = query.Where(x => x.SenderType == request.SenderType);
            }

            if (request.TicketId.HasValue)
            {
                query = query.Where(x => x.TicketId == request.TicketId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }
            response.Value = await query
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
