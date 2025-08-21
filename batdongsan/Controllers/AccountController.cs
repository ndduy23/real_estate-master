using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using batdongsan.Areas.Admin.Controllers;
using batdongsan.Areas.Admin.Model;
using batdongsan.Auth;
using batdongsan.ViewModel;
using Core.Extention;
using Core.Helper;
using Core.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Services.Interfaces;

namespace batdongsan.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserServices _userServices;
        private readonly  ILogger<UsersController>  _logger;
        public AccountController(IUserServices userServices, ILogger<UsersController> logger)
        {
            _userServices = userServices;
            _logger = logger;
        }
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Registration()
        {
            RegistrationModelUser registration = new RegistrationModelUser();
            return View(registration);
        }
        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationModelUser registration)
        {
            if (ModelState.IsValid)
            {
               
                if (!_userServices.UserExsit(registration.UserName))
                {
                    Core.Models.User user = new User()
                    {
                        Active  =true,
                        Role = RoleSystem.Customer,
                        Phone = registration.NumberPhone,
                        Username = registration.UserName,
                        Password =  SecurityHelper.MD5(registration.Password),
                        Name = registration.FullName,
                        Email = registration.Email
                    };
                    var userResult = _userServices.Registration(user);
                    if(userResult != null)
                    {
                         await AuthenticationLogin(userResult,CookieAuthenticationSchemeAreas.CustomerCookie);
                         return RedirectPreserveMethod("~/Home/Index");
                    }
                    else
                    {
                         ModelState.AddModelError("Error","Có lỗi xảy ra");
                    }
                }
                else
                {
                    ModelState.AddModelError("UserName","Tài khoản đã tồn tại");
                }
            }
            return View(registration);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            if (ModelState.IsValid)
            {
                string password = SecurityHelper.MD5(loginModel.Password);
                string userName = Ults.EscapeTags(Ults.EscapeScript(loginModel.UserName));
                var user = _userServices.VerifyUser(userName,password);
                if(user == null)
                {
                    ModelState.AddModelError("Password","Sai tài khoản mật khẩu");
                    return View(loginModel);
                }
                await AuthenticationLogin(user,CookieAuthenticationSchemeAreas.CustomerCookie);
                return RedirectPreserveMethod("~/Home/Index");
            }
            else
            return View(loginModel);
        }
        
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationSchemeAreas.CustomerCookie);
            return RedirectPreserveMethod("~/Home/Index");
        }
        #region Method
        private async Task AuthenticationLogin(User user,string schemeAreas)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.MobilePhone, user.Phone),
                new Claim(ClaimTypes.UserData, user.ToJson())
            };
            var identity = new ClaimsIdentity(claims,schemeAreas.ToString());
            var authProperties = new AuthenticationProperties
            {
                AllowRefresh =true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(300),
            };
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(schemeAreas,principal,authProperties);
        }
        #endregion
    }
}
