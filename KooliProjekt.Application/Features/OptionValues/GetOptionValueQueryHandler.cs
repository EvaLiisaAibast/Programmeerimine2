using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.OptionValues
{
    public class GetOptionValueQueryHandler : IRequestHandler<GetOptionValueQuery, OperationResult<OptionValueDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOptionValueQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<OptionValueDto>> Handle(GetOptionValueQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<OptionValueDto>();

            response.Value = await _unitOfWork.OptionValues.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new OptionValueDto
                {
                    Id = x.Id,
                    ProductOptionId = x.ProductOptionId,
                    ProductOptionName = _unitOfWork.ProductOptions.Query().Where(t => t.Id == x.ProductOptionId).Select(t => t.Name).FirstOrDefault(),
                    Value = x.Value,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
