using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Categories
{
    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, OperationResult<CategoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCategoryQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<CategoryDto>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CategoryDto>();

            response.Value = await _unitOfWork.Categories.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new CategoryDto
                {
                    Id = x.Id,
                    ParentCategoryId = x.ParentCategoryId,
                    ParentCategoryName = _unitOfWork.Categories.Query().Where(t => t.Id == x.ParentCategoryId).Select(t => t.Name).FirstOrDefault(),
                    Name = x.Name,
                    Description = x.Description,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
