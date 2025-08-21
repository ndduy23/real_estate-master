using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Areas.Admin.Model
{
    public class AdsViewModel
    {
       
        public int AdsId { get; set; }
         public int UserId { get; set; }

        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tiêu đề quảng cáo")]
        public string Title { get; set; }

        public int ImageId { get; set; }
        public string PathImages { get; set; }

        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Mô tả")]
        public string Description { get; set; }
        [Display(Name="Lưu ý")]
        public string Note { get; set; }

        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Kích hoạt")]
        public bool IsActived { get; set; }

        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Vị trí quảng cáo")]
        public int TypeLocation { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
