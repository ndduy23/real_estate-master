using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace batdongsan.ViewModel
{
    
    public class PostRegistration 
    {
        public int PostId { get; set; }
        [Display(Name="Tiêu đề")]
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Title { get; set; }

        [Display(Name="Mô tả")]
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Description { get; set; }
       
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Giá")]
        public long Price { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Chiều dọc nhà")]
        public int Length { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Chiều rộng")]
        public int With { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Sồ phòng")]
        public int Rooms { get; set; }
        [Display(Name="Phòng vệ sinh")]
        public string Toilets { get; set; }
        [Display(Name="Số tầng")]
        public string Floors { get; set; }
         [Display(Name="Hướng nhà")]
        public int DirectionType { get; set; }
        [Display(Name="Hợp đồng")]
        public int Contract { get; set; }
        [Display(Name="Danh Mục")]
        public int CategoryId { get; set; }
        [Display(Name="Thời gian đăng bài")]
        public DateTime UploadTime { get; set; } =DateTime.Now;

        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Trạng thái")]
        public int Status { get; set; }
        [Display(Name="Địa chỉ chi tiết")]
        public string  AdressDetail { get; set; }

        [Display(Name="Xã phường")]
        public int WardId { get; set; }
        [Display(Name="Quận huyện")]
        public int DistrictId { get; set; }
        [Display(Name="Thành phố")]
        public int ProvincialId { get; set; }
        public Image[] Images { get; set; }
        public PostProperty[] DataProprety { get; set; }
    }
}
