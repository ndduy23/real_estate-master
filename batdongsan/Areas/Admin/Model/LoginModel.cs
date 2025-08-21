using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Areas.Admin.Model
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Yêu cầu nhập tài khoản!")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Yêu cầu mật khẩu!")]
        public string Password { get; set; }
    }
}
