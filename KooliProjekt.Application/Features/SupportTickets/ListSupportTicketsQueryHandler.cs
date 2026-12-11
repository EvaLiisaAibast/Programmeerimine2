using System;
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

namespace KooliProjekt.Application.Features.SupportTickets
{
    public class ListSupportTicketsQueryHandler : IRequestHandler<ListSupportTicketsQuery, OperationResult<PagedResult<SupportTicketListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListSupportTicketsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<SupportTicketListItemDto>>> Handle(ListSupportTicketsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<SupportTicketListItemDto>>();

            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            {
                response.Value = PagedResult<SupportTicketListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<SupportTicketListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.SupportTickets.Query().AsNoTracking();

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
                query = query.Where(x => x.Subject.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.CustomerId.HasValue)
            {
                query = query.Where(x => x.CustomerId == request.CustomerId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt < request.ToDate.Value.Date.AddDays(1));
            }

            if (request.OnlyOpen.HasValue)
            {
                query = query.Where(x => (x.ClosedAt == DateTime.MinValue) == request.OnlyOpen.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new SupportTicketListItemDto
                {
                    Id = x.Id,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Subject = x.Subject,
                    Priority = x.Priority,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
