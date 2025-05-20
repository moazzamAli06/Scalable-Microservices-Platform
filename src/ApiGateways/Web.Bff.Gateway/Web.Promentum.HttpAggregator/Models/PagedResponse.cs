namespace Web.Promentum.HttpAggregator.Models
{
    public class PagedResponse<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public IEnumerable<T> Data { get; set; }

        public PagedResponse(IEnumerable<T> data, int pageNumber, int pageSize, int totalRecords)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
        }
    }

    public class NetworkPagedResponse<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int UnreadCount { get; set; }
        public IEnumerable<T> Data { get; set; }

        public NetworkPagedResponse(IEnumerable<T> data, int pageNumber, int pageSize, int totalRecords, int unreadCount)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            UnreadCount = unreadCount;
        }
    }
}
