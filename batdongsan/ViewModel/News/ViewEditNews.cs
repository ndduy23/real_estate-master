using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.ViewModel
{
    public class ViewEditNews
    {
        public int NewsId { get; set; }

        [Display(Name = "Tiêu đề")]
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Title { get; set; }

        [Display(Name = "Mô tả ngắn")]
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Description { get; set; }

        [Display(Name = "Metadata")]
        public string Metadata { get; set; }

        [Display(Name = "Nội dung")]
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Body { get; set; }

        [Display(Name = "Danh mục")]
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public int CategoryId { get; set; }

        [Display(Name = "Thứ tự")]
        public int Order { get; set; }

        public string Note { get; set; }

        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public int ImageId { get; set; }

        public ICollection<HashtagNews> HashtagNews { get; set; }
        public Image Image { get; set; }
    }
}
