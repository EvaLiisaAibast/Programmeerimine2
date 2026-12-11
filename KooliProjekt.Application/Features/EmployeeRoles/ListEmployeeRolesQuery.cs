using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EmployeeRoles
{
    /// <summary>
    /// Paging and filter parameters for the EmployeeRoles list.
    /// </summary>
    public class ListEmployeeRolesQuery : IRequest<OperationResult<PagedResult<EmployeeRoleListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Range filter on the row id.</summary>
        public int? MinId { get; set; }
        public int? MaxId { get; set; }

        /// <summary>Free text search over Role.</summary>
        public string Search { get; set; }

        /// <summary>Exact match on Role.</summary>
        public string Role { get; set; }

        /// <summary>Exact match on EmployeeId.</summary>
        public int? EmployeeId { get; set; }
    }
}
