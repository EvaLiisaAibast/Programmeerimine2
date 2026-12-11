using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    /// <summary>
    /// Paging and filter parameters for the Users list.
    /// </summary>
    public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over UserName.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on CustomerId.</summary>
        public int? CustomerId { get; set; }

        /// <summary>Special filter: x.IsAdmin.</summary>
        public bool? OnlyAdmin { get; set; }
    }
}
