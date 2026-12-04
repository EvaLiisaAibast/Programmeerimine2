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

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ListUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<UserListItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<UserListItemDto>>();

            response.Value = await _unitOfWork.Users.Query()
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new UserListItemDto
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    IsAdmin = x.IsAdmin,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
