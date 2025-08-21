using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using batdongsan.ViewModel;
using Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Services.Enum;
using Services.FilterModel;
using Services.Interfaces;
using Services.OutputModel;

namespace batdongsan.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(AuthenticationSchemes = "Admin")]
    //[Authorize(Roles = "Admin")]
    public class NewsController : Controller
    {
        private readonly INewsServices _newsServices;
        private readonly ICategoriesServices _categoriesServices;

        private readonly IMapper _mapper;

        public NewsController(IMapper mapper, INewsServices newsServices, ICategoriesServices categoriesServices)
        {
            _newsServices = newsServices;
            _mapper = mapper;
            _categoriesServices = categoriesServices;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        // GET: NewsController
        public async Task<IActionResult> List(FilterNews filterNews, string IsLoad)
        {
            int total = 0;
            var item = new List<News>();
            IEnumerable<News> model = null;
            (item, total) = await _newsServices.GetNewsAsync(filterNews);
            model = total > 0 ? item : null;
            var modelOutput = new NewsOutputModel();
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }

        // GET: NewsController/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var news = new News() { Order = -99 };

            if(id.HasValue && id > 0)
            {
                news = await _newsServices.GetNewsByIdAsync(id.Value);
            }

            var model = _mapper.Map<ViewEditNews>(news);

            var category = await _categoriesServices.GetByTypeAsync(CategoryType.News);

            ViewData["Category"] = category.Select(x =>
                                  new SelectListItem
                                  {
                                      Value = x.CategoryId.ToString(),
                                      Text = x.Title
                                  }).ToList();

            return View(model);
        }

        // POST: NewsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, ViewEditNews news)
        {
            News res = new News();
            MessageModel messageModel = new MessageModel();
            try
            {
                if (ModelState.IsValid)
                {
                    var item = _mapper.Map<News>(news);

                    if (id.HasValue)
                    {
                        res = await _newsServices.UpdateAsync(id.Value, item);
                        if (res != null)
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
                    {
                        res = await _newsServices.CreateAsync(item);
                        if (res != null)
                        {
                            messageModel.Code = CodeMessage.Success;
                            messageModel.Message = "Thêm mới thành công";
                        }
                        else
                        {
                            messageModel.Code = CodeMessage.Error;
                            messageModel.Message = "Thêm mới thất bại";
                        }
                    }
                }
                else
                    return View(news);

                TempData["MessageModel"] = JsonConvert.SerializeObject(messageModel);
                return RedirectPreserveMethod("~/Admin/News");
            }
            catch
            {
                return View(news);
            }
        }

        // POST: NewsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
