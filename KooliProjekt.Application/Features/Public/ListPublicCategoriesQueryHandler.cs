using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class ListPublicCategoriesQueryHandler : IRequestHandler<ListPublicCategoriesQuery, OperationResult<IList<PublicCategoryDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListPublicCategoriesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<IList<PublicCategoryDto>>> Handle(ListPublicCategoriesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<IList<PublicCategoryDto>>();

            var query = _unitOfWork.Categories.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(x => x.Name.Contains(search));
            }

            if (request.ParentCategoryId.HasValue)
            {
                query = query.Where(x => x.ParentCategoryId == request.ParentCategoryId.Value);
            }

            if (request.OnlyWithProducts.HasValue)
            {
                if (request.OnlyWithProducts.Value)
                {
                    query = query.Where(x => _unitOfWork.Products.Query().Any(p => p.CategoryId == x.Id && p.Status == "Active"));
                }
                else
                {
                    query = query.Where(x => !_unitOfWork.Products.Query().Any(p => p.CategoryId == x.Id && p.Status == "Active"));
                }
            }

            response.Value = await query
                .OrderBy(x => x.Name)
                .Select(x => new PublicCategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    ProductCount = _unitOfWork.Products.Query().Count(p => p.CategoryId == x.Id && p.Status == "Active")
                })
                .ToListAsync(cancellationToken);

            return response;
        }
    }
}
