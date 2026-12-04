using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.CampaignProducts
{
    public class GetCampaignProductQueryHandler : IRequestHandler<GetCampaignProductQuery, OperationResult<CampaignProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCampaignProductQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<CampaignProductDto>> Handle(GetCampaignProductQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CampaignProductDto>();

            response.Value = await _unitOfWork.CampaignProducts.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new CampaignProductDto
                {
                    Id = x.Id,
                    CampaignId = x.CampaignId,
                    CampaignName = _unitOfWork.Campaigns.Query().Where(t => t.Id == x.CampaignId).Select(t => t.Name).FirstOrDefault(),
                    ProductId = x.ProductId,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    DiscountPercent = x.DiscountPercent,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
