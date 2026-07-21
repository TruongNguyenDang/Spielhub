using System.Collections.Generic;

namespace Spielhub.DTOs.Common
{
    // <T> gọi là Genneric
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { set; get; }

        public int TotalPage => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}

