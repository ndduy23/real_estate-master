using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace batdongsan.Controllers
{
    public class ErrorPage : Controller
    {
        public IActionResult Page404()
        {
            return View();
        }
        public IActionResult Page401()
        {
            return View();
        }
        public IActionResult Page401Admin()
        {
            return View();
        }
    }
}
