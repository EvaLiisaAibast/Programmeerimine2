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

namespace KooliProjekt.Application.Features.Campaigns
{
    public class ListCampaignsQueryHandler : IRequestHandler<ListCampaignsQuery, OperationResult<PagedResult<CampaignListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCampaignsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CampaignListItemDto>>> Handle(ListCampaignsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CampaignListItemDto>>();

            response.Value = await _unitOfWork.Campaigns.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new CampaignListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Status = x.Status,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
