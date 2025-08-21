using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace batdongsan.Areas.Admin.Model
{
    public class CategoryViewModel 
    {
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tên danh mục")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tên mô tả")]
        public string Description { get; set; }
        [Display(Name="Ghi chú")]
        public string Note { get; set; }
        [Display(Name="Loại danh mục")]
        public int TypeId { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
