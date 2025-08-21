using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FilterModel
{
    public class FilterNews : IFilter
    {
        public string OrderBy { get; set; } = string.Empty;
        public int CategoryId { get; set; } = 0;
        public string Titile { get; set; } = string.Empty;
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsOrderByDescending { get; set; } = true;
    }
}
