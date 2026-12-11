using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class ListPublicProductsQueryHandler : IRequestHandler<ListPublicProductsQuery, OperationResult<PagedResult<PublicProductListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListPublicProductsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<PublicProductListItemDto>>> Handle(ListPublicProductsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<PublicProductListItemDto>>();

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount > request.MaxAmount)
            {
                response.Value = PagedResult<PublicProductListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Products.Query()
                .AsNoTracking()
                .Where(x => x.Status == "Active");

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Name.Contains(search));
            }

            if (request.CategoryId > 0)
            {
                query = query.Where(x => x.CategoryId == request.CategoryId);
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
                .OrderBy(x => x.Name)
                .Select(x => new PublicProductListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CategoryName = _unitOfWork.Categories.Query().Where(t => t.Id == x.CategoryId).Select(t => t.Name).FirstOrDefault(),
                    BrandName = _unitOfWork.Brands.Query().Where(t => t.Id == x.BrandId).Select(t => t.Name).FirstOrDefault(),
                    Price = x.Price,
                    ImageUrl = x.ImageUrl
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
