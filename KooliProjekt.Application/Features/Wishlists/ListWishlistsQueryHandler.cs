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

namespace KooliProjekt.Application.Features.Wishlists
{
    public class ListWishlistsQueryHandler : IRequestHandler<ListWishlistsQuery, OperationResult<PagedResult<WishlistListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListWishlistsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<WishlistListItemDto>>> Handle(ListWishlistsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<WishlistListItemDto>>();

            response.Value = await _unitOfWork.Wishlists.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new WishlistListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    ItemCount = _unitOfWork.WishlistItems.Query().Count(t => t.WishlistId == x.Id),
                    CreatedAt = x.CreatedAt,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
