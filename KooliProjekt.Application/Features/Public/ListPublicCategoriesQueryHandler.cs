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

            response.Value = await _unitOfWork.Categories.Query()
                .AsNoTracking()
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
