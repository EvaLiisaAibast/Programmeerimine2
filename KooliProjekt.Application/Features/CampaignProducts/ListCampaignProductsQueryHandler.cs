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

namespace KooliProjekt.Application.Features.CampaignProducts
{
    public class ListCampaignProductsQueryHandler : IRequestHandler<ListCampaignProductsQuery, OperationResult<PagedResult<CampaignProductListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCampaignProductsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CampaignProductListItemDto>>> Handle(ListCampaignProductsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CampaignProductListItemDto>>();

            response.Value = await _unitOfWork.CampaignProducts.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new CampaignProductListItemDto
                {
                    Id = x.Id,
                    CampaignName = _unitOfWork.Campaigns.Query().Where(t => t.Id == x.CampaignId).Select(t => t.Name).FirstOrDefault(),
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    DiscountPercent = x.DiscountPercent,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
