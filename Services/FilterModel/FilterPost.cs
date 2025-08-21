using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FilterModel
{
    public class FilterPost : IFilter
    {
        public int[] OrderBy { get; set; }
        public int TerritoriesId { get; set; } =0;
        public int UserId { get; set; }
        public int CategoryId { get; set; } = 0;
        public int FromArea { get; set; } = 0;
        public int ToArea { get; set; } = 0;
        public int Status { get; set; } = 0;
        public int FromPrice { get; set; } =0;
        public int ToPrice { get; set; } =0;
        public string Titile { get; set; } = string.Empty;
        public int Contract { get; set; } = 0;
        public int DirectionType { get; set; } = 0;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int PageIndex {get;set;} = 1;
        public int PageSize {get;set;} = 10;
    }
}
