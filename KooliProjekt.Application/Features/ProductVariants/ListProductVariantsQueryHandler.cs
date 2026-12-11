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

namespace KooliProjekt.Application.Features.ProductVariants
{
    public class ListProductVariantsQueryHandler : IRequestHandler<ListProductVariantsQuery, OperationResult<PagedResult<ProductVariantListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListProductVariantsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<ProductVariantListItemDto>>> Handle(ListProductVariantsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<ProductVariantListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<ProductVariantListItemDto>.Empty();
                return response;
            }

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<ProductVariantListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.ProductVariants.Query().AsNoTracking();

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
                query = query.Where(x => x.ProductCode.Contains(search) || x.Barcode.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.ProductId.HasValue)
            {
                query = query.Where(x => x.ProductId == request.ProductId.Value);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(x => x.Price >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(x => x.Price <= request.MaxAmount.Value);
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ProductVariantListItemDto
                {
                    Id = x.Id,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    ProductCode = x.ProductCode,
                    Price = x.Price,
                    Status = x.Status,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
