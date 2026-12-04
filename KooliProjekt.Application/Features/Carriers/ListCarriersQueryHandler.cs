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

namespace KooliProjekt.Application.Features.Carriers
{
    public class ListCarriersQueryHandler : IRequestHandler<ListCarriersQuery, OperationResult<PagedResult<CarrierListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListCarriersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<CarrierListItemDto>>> Handle(ListCarriersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarrierListItemDto>>();

            response.Value = await _unitOfWork.Carriers.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new CarrierListItemDto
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
