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

namespace KooliProjekt.Application.Features.Brands
{
    public class ListBrandsQueryHandler : IRequestHandler<ListBrandsQuery, OperationResult<PagedResult<BrandListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListBrandsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<BrandListItemDto>>> Handle(ListBrandsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<BrandListItemDto>>();

            if (request.MinId.HasValue && request.MaxId.HasValue && request.MinId > request.MaxId)
            {
                response.Value = PagedResult<BrandListItemDto>.Empty();
                return response;
            }

            var query = _unitOfWork.Brands.Query().AsNoTracking();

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
                query = query.Where(x => x.Name.Contains(search) || x.Website.Contains(search));
            }
            response.Value = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new BrandListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Website = x.Website,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
