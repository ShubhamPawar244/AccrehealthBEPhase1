namespace WebAPI.Helpers.Common
{
    public class CommonGetListParams
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
    }
}
