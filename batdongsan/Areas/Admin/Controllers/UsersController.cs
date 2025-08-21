using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Models;
using batdongsan.Areas.Admin.Model;
using Core.Helper;
using Services.Interfaces;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication;
using System;
using batdongsan.Auth;
using Core.Extention;
using Services.FilterModel;
using Services.OutputModel;
using AutoMapper;

namespace batdongsan.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        private readonly IUserServices _userServices;
        private readonly  ILogger<UsersController>  _logger;
        private readonly BatdongsanContext _context;
        private readonly IMapper _mapper;


        public UsersController(IUserServices userServices, 
            ILogger<UsersController> logger,
            IMapper mapper
        )
        {
            _userServices = userServices;
            _logger = logger;
            _mapper = mapper;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> List(FilterUser filterUser,string IsLoad)
        {
            int total = 0;
            IEnumerable<User> model = null;
            var item = _userServices.GetList(filterUser, out total);
            model = total > 0 ? item : null;
            var modelOutput = new UserOutputModel();
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            if (ModelState.IsValid)
            {
                string password = SecurityHelper.MD5(loginModel.Password);
                string userName = Ults.EscapeTags(Ults.EscapeScript(loginModel.UserName));
                var user = _userServices.VerifyUser(userName,password);
               
              
                if(user == null)
                {
                    ModelState.AddModelError("ModelOnly","Sai tài khoản mật khẩu");
                    return View(loginModel);
                }
                if (user.IsAdmin)
                {
                    await AuthenticationLogin(user,CookieAuthenticationSchemeAreas.AdminCookie);
                    return RedirectPreserveMethod("/Admin/Home/Index");
                }
                else
                {
                    ModelState.AddModelError("ModelOnly","Sai tài khoản mật khẩu");
                    return View(loginModel);
                }
                
            }
            else
            return View(loginModel);
        }
        // GET: Admin/Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Admin/Users/Create
        public IActionResult Create()
        {
          
            return View();
        }

        // POST: Admin/Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
               if (!_userServices.UserExsit(model.UserName))
                {
                    Core.Models.User user = new User()
                    {
                        Active  =true,
                        Role = RoleSystem.Admin,
                        Phone = model.NumberPhone,
                        Username = model.UserName,
                        Password =  SecurityHelper.MD5(model.Password),
                        Name = model.FullName,
                        Email = model.Email
                    };
                    var userResult = _userServices.Registration(user);
                    if(userResult != null)
                    {
                         await AuthenticationLogin(userResult,CookieAuthenticationSchemeAreas.AdminCookie);
                         return RedirectPreserveMethod("~/Admin/Users/Index");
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
            return View(model);
        }

        // GET: Admin/Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user =  _userServices.GetById(id.Value);
            var userView  =_mapper.Map<UserEditViewModel>(user); 
            if (user == null)
            {
                return NotFound();
            }
            return View(userView);
        }

        // POST: Admin/Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Role,Delete,UserId,Username,Password,Salt,Name,Status,Phone,Email,Note,Active,IsAdmin,Created,Updated")] User user)
        {
            if (id != user.UserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        #region Method
        public async Task AuthenticationLogin(User user,string schemeAreas)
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
        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
