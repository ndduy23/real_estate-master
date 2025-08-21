

namespace Services.FilterModel
{
    public class FilterUser : IFilter
    {
        public string NumberPhone { get; set; }
        public string Email { get; set; }
        public string Roles { get; set; }
        public string UserName { get; set; }
        public int PageIndex {get;set;} = 1;
        public int PageSize {get;set;} = 10;
    }
}
