using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        /// <summary>
        /// An empty page. The caller uses it when the filter values can never match.
        /// </summary>
        public static PagedResult<T> Empty()
        {
            return new PagedResult<T>
            {
                CurrentPage = 1,
                PageCount = 0,
                PageSize = 0,
                RowCount = 0,
                Results = new List<T>()
            };
        }
    }
}
