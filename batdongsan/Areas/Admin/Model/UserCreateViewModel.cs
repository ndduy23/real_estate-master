using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Areas.Admin.Model
{
    public class UserCreateViewModel
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tên")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tài khoản")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Số điện thoại")]
        public string NumberPhone { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Mật khẩu")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Compare(nameof(Password), ErrorMessage = "Mật khẩu không khớp")]
        [Display(Name="Xác nhận mật khẩu")]
        public string PasswordConfirm { get; set; }
    }
    
    public class UserEditViewModel
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tên")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Tài khoản")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Display(Name="Số điện thoại")]
        public string NumberPhone { get; set; }
    }
}
