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
    public class PropertyController : Controller
    {
        // GET: HomeController1
        private readonly IPropertyServices _propertyService;
        private readonly ILogger<PostsController> _logger;
        private readonly IMapper _mapper;


        public PropertyController(IPropertyServices propertyService, ILogger<PostsController> logger,IMapper mapper)
        {
            _propertyService = propertyService;
            _logger = logger;
            _mapper = mapper;
        }

        public ActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> List(FilterProprety filter,string IsLoad)
        {
            int total = 0;
            IEnumerable<Property> model = null;
            var item = _propertyService.GetList(filter, out total);
            model = total > 0 ? item : null;
            var modelOutput = new PropretyOutputModel();
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }
       

        public ActionResult Create()
        {
            PropretyCreateViewModel model = new PropretyCreateViewModel();
            return View(model);
        }

        // POST: HomeController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PropretyCreateViewModel model)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var propretyObj = _mapper.Map<Property>(model);
                    var objResult =  _propertyService.Create(propretyObj);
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
                return RedirectPreserveMethod("~/Admin/Property/Index");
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
            var objEdit = _propertyService.GetById(id);
            var viewEditObject = _mapper.Map<PropretyCreateViewModel>(objEdit);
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
                return RedirectPreserveMethod("~/Admin/Property/Index");

            }
            return View(viewEditObject);
        }

        // POST: HomeController1/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PropretyCreateViewModel model)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var propretyObj = _mapper.Map<Property>(model);
                    if (_propertyService.Update(id, propretyObj))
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
                    return RedirectPreserveMethod("~/Admin/Property/Index");
                }
                else
                    return View(model);
            }
            catch
            {
                return View(model);
            }
        }


        // POST: HomeController1/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                    var obj = _propertyService.GetById(id);
                    if (_propertyService.Delete(obj))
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
