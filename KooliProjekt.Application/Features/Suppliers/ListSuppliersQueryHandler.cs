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

namespace KooliProjekt.Application.Features.Suppliers
{
    public class ListSuppliersQueryHandler : IRequestHandler<ListSuppliersQuery, OperationResult<PagedResult<SupplierListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListSuppliersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<SupplierListItemDto>>> Handle(ListSuppliersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<SupplierListItemDto>>();

            response.Value = await _unitOfWork.Suppliers.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new SupplierListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    ContactEmail = x.ContactEmail,
                    Phone = x.Phone,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
