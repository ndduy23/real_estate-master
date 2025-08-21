using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Areas.Admin.Model
{
    public class PropretyCreateViewModel
    {
        public int PropertyId { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tên thuộc tính")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Mô tả")]
        public string Description { get; set; }
        public string Note { get; set; }
    }
}
