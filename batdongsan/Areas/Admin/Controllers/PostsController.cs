using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Core.Models;
using Services.FilterModel;
using Services.Interfaces;
using Services.OutputModel;
using Microsoft.Extensions.Logging;
using batdongsan.ViewModel;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using batdongsan.ViewModel.Post;
using Services.Result;
using Newtonsoft.Json;
using Core.Enum;
using Core.Helper;

namespace batdongsan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes ="Admin")]
    [Authorize(Roles ="Admin")]

    public class PostsController : Controller
    {
        private readonly IPostSerivces _postSerivces;
        private readonly ITerritoriesService _territoriesService;
        private readonly IImageServices _imageServices;
        private readonly Services.Interfaces.ICategoriesServices _categoriesServices;
        private readonly IPropertyServices _propertyService;
        private readonly BatdongsanContext _context;
        private readonly ILogger<PostsController> _logger;
        private readonly IMapper _mapper;

        public PostsController(
            IPostSerivces postSerivces,
            IImageServices _imageServices,
            IMapper mapper,
            ITerritoriesService territoriesService,
            ILogger<PostsController> logger,
            IPropertyServices propertyService,
            Services.Interfaces.ICategoriesServices categoriesService
        )
        {
            _propertyService = propertyService;
            _categoriesServices = categoriesService;
            _postSerivces = postSerivces;
            _territoriesService = territoriesService;
            _logger = logger;
            _mapper = mapper;
        }

        // GET: Admin/Posts
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> IndexPending()
        {
            FilterPost filterPost = new FilterPost();
            filterPost.FromDate =DateTime.Now;
            return View(filterPost);
        }
        public async Task<IActionResult> List(FilterPost filterPost,string IsLoad)
        {
            int total = 0;
            IEnumerable<Post> model = null;
            var item = _postSerivces.GetPosts(filterPost, out total);
            model = total > 0 ? item : null;
            var modelOutput = new PostOutputModel();
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }

        // GET: Admin/Posts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Category)
                .Include(p => p.Territories)
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.PostId == id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        // GET: Admin/Posts/Create
        public IActionResult Create()
        {
            PostRegistration post = new PostRegistration();
            ViewData["CategoryId"] = new SelectList(_categoriesServices.GetAll(), "CategoryId","Title");
            ViewData["PropertyId"] = new SelectList(_propertyService.GetAll(), "PropertyId","Name");
            var lstContractType = Enum.GetValues(typeof(ContractType)).Cast<ContractType>().Select(v => new SelectListItem {
                Text =  Ults.GetDescription((ContractType)v),
                Value = ((int)v).ToString()
            }).ToList();
            var lstDirectionType = Enum.GetValues(typeof(DirectionType)).Cast<DirectionType>().Select(v => new SelectListItem {
                Text = Ults.GetDescription((DirectionType)v),
                Value = ((int)v).ToString()
            }).ToList();
            ViewData["DirectionType"] = new SelectList(lstDirectionType, "Value","Text");
            ViewData["ContractType"] = new SelectList(lstContractType, "Value","Text");
            return View(post);
        }

        // POST: Admin/Posts/Create
       
        [HttpPost]
        public async Task<IActionResult> Create(PostRegistration postRes)
        {
            PostResult postResult = new PostResult();
            if (ModelState.IsValid)
            {
                var post = _mapper.Map<Post>(postRes);
                var Ids = new int[] {};
                if(postRes.Images?.Count() > 0)
                {
                    Ids = postRes.Images.Select(x=>x.ImageId).ToArray();
                }    
                postResult = _postSerivces.CreatePost(post,postProperty:postRes.DataProprety?.ToList(),IdsImage:Ids);
                if(postResult.Code == CodeMessage.Success)
                    postResult.MessageError.Add("Tạo bài viết thành công!");
                return Json(postResult);
            }
            else
            {
                postResult.Code = CodeMessage.Warn;
                postResult.MessageError.Add("Kiểm tra lại các trường dữ liệu");
            }
            ViewData["PropertyId"] = new SelectList(_propertyService.GetAll(), "PropertyId","Name");
            ViewData["CategoryId"] = new SelectList(_categoriesServices.GetAll(), "CategoryId", "CategoryId");
            string messages = "";
            postResult.MessageError.ForEach(x => {
                messages = messages + x + ",";
            });
            messages = messages.Trim(',');
             TempData["MessageModel"] = JsonConvert.SerializeObject(new MessageModel(){ 
                Code = postResult.Code,
                Message =  postResult.Code == CodeMessage.Success ? "Cập nhập thành công" : messages
            });
            return Json(postResult);
        }

        // GET: Admin/Posts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var post = _postSerivces.GetById(id.Value);
            if (post == null)
            {
                return NotFound();
            }
            PostRegistration postRegistration = new PostRegistration();
            postRegistration  =_mapper.Map<PostRegistration>(post);
            var district = new Territories();
            var provin = new Territories();
            var ward = _territoriesService.GetById(postRegistration.WardId);
            if(ward != null)
                 district =  _territoriesService.GetById(ward.Parent.Value);
            if(district!= null)
                provin =  _territoriesService.GetById(district.Parent.Value);
            postRegistration.WardId = ward.TerritoriesID;
            postRegistration.DistrictId = district.TerritoriesID;
            postRegistration.ProvincialId = provin.TerritoriesID;
            var lstContractType = Enum.GetValues(typeof(ContractType)).Cast<ContractType>().Select(v => new SelectListItem {
                Text =  Ults.GetDescription((ContractType)v),
                Value = ((int)v).ToString()
            }).ToList();
            var lstDirectionType = Enum.GetValues(typeof(DirectionType)).Cast<DirectionType>().Select(v => new SelectListItem {
                Text = Ults.GetDescription((DirectionType)v),
                Value = ((int)v).ToString()
            }).ToList();
            ViewData["DirectionType"] = new SelectList(lstDirectionType, "Value","Text");
            ViewData["ContractType"] = new SelectList(lstContractType, "Value","Text");
            ViewData["CategoryId"] = new SelectList(_categoriesServices.GetAll(), "CategoryId", "CategoryId",postRegistration.CategoryId);
            ViewData["PropertyId"] = new SelectList(_propertyService.GetAll(), "PropertyId","Name");
            return View(postRegistration);
        }

        // POST: Admin/Posts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Edit(int id, PostRegistration postRes)
        {
            PostResult postResult = new PostResult();
            if (id != postRes.PostId)
            {
                return NotFound();
            }

           if (ModelState.IsValid)
           {
                var post = _mapper.Map<Post>(postRes);
                var Ids = new int[] {};
                if(postRes.Images?.Count() > 0)
                {
                    Ids = postRes.Images.Select(x=>x.ImageId).ToArray();
                }    
                 postResult = _postSerivces.UpdatePost(id,post,postProperty:postRes.DataProprety?.ToList(),IdsImage:Ids);
                string messages = "";
                postResult.MessageError.ForEach(x => {
                    messages = messages + x + ",";
                });
                messages = messages.Trim(',');
                TempData["MessageModel"] = JsonConvert.SerializeObject(new MessageModel(){ 
                    Code = postResult.Code,
                    Message =  postResult.Code == CodeMessage.Success ? "Cập nhập thành công" : messages
                });
                return Json(postResult);
            }
            ViewData["CategoryId"] = new SelectList(_categoriesServices.GetAll(), "CategoryId", "CategoryId", postRes.CategoryId);
            ViewData["PropertyId"] = new SelectList(_propertyService.GetAll(), "PropertyId","Name");
            return Json(postResult);
        }

        // GET: Admin/Posts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Category)
                .Include(p => p.Territories)
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.PostId == id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        // POST: Admin/Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(UpdateStatusPost updateStatus)
        {
            MessageModel messageModel = new MessageModel();
            if (_postSerivces.UpdateStatus(updateStatus.Id, updateStatus.Status))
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
        private bool PostExists(int id)
        {
            return _context.Posts.Any(e => e.PostId == id);
        }
      
    }
}
