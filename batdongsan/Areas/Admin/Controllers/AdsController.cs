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
    public class AdsController : Controller
    {
        private readonly IAdsServices _adsServices;
        private readonly ILogger<AdsController> _logger;
        private readonly IMapper _mapper;
        public AdsController(IAdsServices adsServices, ILogger<AdsController> logger, IMapper mapper)
        {
            _adsServices = adsServices;
            _logger = logger;
            _mapper = mapper;
        }


        // GET: AdsController
        public ActionResult Index()
        {
            return View();
        }

         public async Task<IActionResult> List(FilterAds filter,string IsLoad)
        {
            int total = 0;
            IEnumerable<Ads> model = null;
            var item = _adsServices.GetList(filter, out total);
            model = total > 0 ? item : null;
            var modelOutput = new AdsOutputModel();
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }
        public ActionResult Create()
        {
            AdsViewModel model = new AdsViewModel();
            return View(model);
        }
        // GET: AdsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AdsViewModel model)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var entity = _mapper.Map<Ads>(model);
                    var objResult =  _adsServices.Create(entity);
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
                return RedirectPreserveMethod("~/Admin/Ads/Index");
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
            var objEdit = _adsServices.GetById(id);
            var viewEditObject = _mapper.Map<AdsViewModel>(objEdit);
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
                return RedirectPreserveMethod("~/Admin/Ads/Index");

            }
            return View(viewEditObject);
        }

        // POST: HomeController1/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, AdsViewModel model)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var propretyObj = _mapper.Map<Ads>(model);
                    if (_adsServices.Update(id, propretyObj))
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
                else
                    return View(model);
            }
            catch
            {
                return View(model);
            }
        }
        [HttpPost]
        public ActionResult Delete(int id)
        {
            MessageModel messageModel = new MessageModel();
            try
            {
                    var obj = _adsServices.GetById(id);
                    if (_adsServices.Delete(obj))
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
