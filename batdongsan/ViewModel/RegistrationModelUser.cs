using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace batdongsan.ViewModel
{
    public class RegistrationModelUser 
    {
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string UserName { get; set; }
         [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Email { get; set; }
         [Required(ErrorMessage = "Trường là bắt buộc!")]
         public string NumberPhone { get; set; }
         [Required(ErrorMessage = "Trường là bắt buộc!")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Trường là bắt buộc!")]
        [Compare(nameof(Password), ErrorMessage = "Mật khẩu không khớp")]
        public string PasswordConfirm { get; set; }
    }
}
