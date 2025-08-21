using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.ViewModel
{
    public class ViewSearchPost
    {
        public string Query { get; set; } = "";
        public int CategoryId { get; set; } = 0;
        public int ProvinceId { get; set; } = 0;
        public int FromArea { get; set; } = 0;
        public int ToArea { get; set; } = 0;
        public int FromPrice { get; set; } = 0;
        public int ToPrice { get; set; } = 0;
        public int DistrictId { get; set; } = 0;
        public int WardId { get; set; } = 0;
        public int Contract { get; set; } = 0;
        public int DirectionType { get; set; } = 0;
        public bool IsExtend { get; set; } = false;
        public List<Category> Category{ get; set; }
    }
}
