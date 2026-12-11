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

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<CampaignProductListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<CampaignProductListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.CampaignProducts.Query().AsNoTracking();

            if (request.MinId.HasValue)
            {
                query = query.Where(x => x.Id >= request.MinId.Value);
            }

            if (request.MaxId.HasValue)
            {
                query = query.Where(x => x.Id <= request.MaxId.Value);
            }

            if (request.CampaignId.HasValue)
            {
                query = query.Where(x => x.CampaignId == request.CampaignId.Value);
            }

            if (request.ProductId.HasValue)
            {
                query = query.Where(x => x.ProductId == request.ProductId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.DiscountPercent >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.DiscountPercent <= request.MaxAmount.Value);
            }
            response.Value = await query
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
