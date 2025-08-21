using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using batdongsan.Areas.Admin.Model;
using batdongsan.ViewModel;
using Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Services.FilterModel;
using Services.Interfaces;
using Services.OutputModel;

namespace batdongsan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes ="Admin")]
    [Authorize(Roles ="Admin")]
    public class CategoryController : Controller
    {
        private readonly Services.Interfaces.ICategoriesServices _categoriesServices;
        private readonly ILogger<CategoryController> _logger;
        private readonly IMapper _mapper;

        public CategoryController(Services.Interfaces.ICategoriesServices categoriesServices, ILogger<CategoryController> logger, IMapper mapper)
        {
            _categoriesServices = categoriesServices;
            _logger = logger;
            _mapper = mapper;
        }



        // GET: CategoryController
        public ActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(FilterCategory filter,string IsLoad)
        {
            int total = 0;
            IEnumerable<Category> model = null;
            var item = _categoriesServices.GetList(filter, out total);
            model = total > 0 ? item : null;
            var modelOutput = new CategoryOutputModel();
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }
        public ActionResult Create()
        {
            CategoryViewModel model = new CategoryViewModel();
            return View(model);
        }
        // GET: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoryViewModel model)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var entity = _mapper.Map<Category>(model);
                    var objResult =  _categoriesServices.Create(entity);
                    if (objResult != null)
                    {
                        messageModel.Code = CodeMessage.Success;
                        messageModel.Message = "Cập nhật thành công";
                    }
                    else
                    {
                        messageModel.Code = CodeMessage.Error;
                        messageModel.Message = "Cập nhật thất bại";
                    }

                }
                else
                    return View(model);
                TempData["MessageModel"] = JsonConvert.SerializeObject(messageModel);
                return RedirectPreserveMethod("~/Admin/Category/Index");
            }
            catch
            {
                return View(model);
            }
        }

        // GET: HomeController1/Edit/5
        public ActionResult Edit(int id)
        {
            MessageModel messageModel = new MessageModel();
            var objEdit = _categoriesServices.GetById(id);
            var viewEditObject = _mapper.Map<CategoryViewModel>(objEdit);
            if (objEdit != null)
            {
                messageModel.Code = CodeMessage.Success;
                messageModel.Message = "Cập nhật thành công";

            }
            else
            {
                messageModel.Code = CodeMessage.Error;
                messageModel.Message = "Không tìm thấy thuộc tính";
                TempData["MessageModel"] = JsonConvert.SerializeObject(messageModel);
                return RedirectPreserveMethod("~/Admin/Category/Index");

            }
            return View(viewEditObject);
        }

        // POST: HomeController1/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, CategoryViewModel model)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var propretyObj = _mapper.Map<Category>(model);
                    if (_categoriesServices.Update(id, propretyObj))
                    {
                        messageModel.Code = CodeMessage.Success;
                        messageModel.Message = "Cập nhật thành công";
                    }
                    else
                    {
                        messageModel.Code = CodeMessage.Error;
                        messageModel.Message = "Cập nhật thất bại";
                    }
                    TempData["MessageModel"] = JsonConvert.SerializeObject(messageModel);
                    return RedirectPreserveMethod("~/Admin/Category/Index");
                }
                else
                    return View(model);
            }
            catch
            {
                return View(model);
            }
        }

        // POST: CategoryController/Delete/5
       [HttpPost]
        public ActionResult Delete(int id)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                    var obj = _categoriesServices.GetById(id);
                    if (_categoriesServices.Delete(obj))
                    {
                        messageModel.Code = CodeMessage.Success;
                        messageModel.Message = "Cập nhật thành công";
                    }
                    else
                    {
                        messageModel.Code = CodeMessage.Error;
                        messageModel.Message = "Cập nhật thất bại";
                    }
                    TempData["MessageModel"] = JsonConvert.SerializeObject(messageModel);
                    return RedirectPreserveMethod("~/Admin/Ads/Index"); 
            }
            catch
            {
                return View();
            }
        }
    }
}
