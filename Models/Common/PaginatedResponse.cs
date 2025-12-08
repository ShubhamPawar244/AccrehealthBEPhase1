using System.Collections.Generic;

namespace WebAPI.Models.Common
{
    public class PaginatedResponse<T>
    {
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public List<T> Records { get; set; }
    }

}
