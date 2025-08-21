using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Core.Models;
using Services.Interfaces;
using AutoMapper;
using batdongsan.ViewModel;
using Services.FilterModel;
using Services.Enum;
using Services.OutputModel;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Core;
using Services.Result;
using batdongsan.ViewModel.Post;
using Newtonsoft.Json;
using Core.Enum;
using Core.Helper;

namespace batdongsan.Controllers
{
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
        private readonly INewsServices _newsServices;
        private readonly IAdsServices _adsServices;
        public PostsController(
            IPostSerivces postSerivces,
            IAdsServices adsServices,
            IImageServices _imageServices,
            IMapper mapper,
            ITerritoriesService territoriesService,
            ILogger<PostsController> logger,
            IPropertyServices propertyService,
            Services.Interfaces.ICategoriesServices categoriesService,
            INewsServices newsServices
        )
        {
            _propertyService = propertyService;
            _categoriesServices = categoriesService;
            _postSerivces = postSerivces;
            _territoriesService = territoriesService;
            _logger = logger;
            _mapper = mapper;
            _adsServices =adsServices;
            _newsServices = newsServices;
        }

        // GET: News
        public async Task<IActionResult> Index(string q, int categoryId = 0, int directionType = 0, int contract = 0, int ProvinceId = 0, int DistrictId = 0, int WardId = 0, int fromPrice = 0, int toPrice = 0, int fromArea = 0, int toArea = 0, int page = 1, int count = 10)
        {
            count = count >= 25 || count <= 0 ? 25 : count;
            page = page <= 0 ? 1 : page;
            var postLatest = new List<Post>();
            var news = new List<News>();
            int total = 1;

            var category = await _categoriesServices.GetByTypeAsync(CategoryType.Post);

            int territoriesId = 0;

            if(ProvinceId != 0)
                territoriesId = ProvinceId;
            if (DistrictId != 0)
                territoriesId = DistrictId;
            if(WardId != 0)
                territoriesId = WardId;

            var filter = new FilterPost()
            {
                Titile = q,
                TerritoriesId = territoriesId,
                CategoryId = categoryId,
                FromArea = fromArea,
                ToArea = toArea,
                FromPrice = fromPrice,
                ToPrice = toPrice,
                PageSize = count,
                PageIndex = page,
                Contract = contract,
                DirectionType = directionType,
                OrderBy = new int[] { (int)PostOrderByType.OrderByUploadTimeDesc }
            };

            (postLatest, total) = await _postSerivces.GetPostsAsync(filter);
            var postLatestView = _mapper.Map<List<ViewCardPost>>(postLatest);

            (news, _) = await _newsServices.GetNewsAsync(new FilterNews() { PageSize = 10, PageIndex = 1, OrderBy = nameof(News.UploadTime) });
            ViewData["News"] = _mapper.Map<List<ViewCardNews>>(news);

            var viewSearchPost = new ViewSearchPost()
            {
                FromArea = fromArea,
                ToArea = toArea,
                FromPrice = fromPrice,
                ToPrice = toPrice,
                CategoryId = categoryId,
                ProvinceId = ProvinceId,
                DistrictId = DistrictId,
                WardId = WardId,
                DirectionType = directionType,
                Contract = contract,
                Query = q,
                Category = category
            };

            List<Ads> adsLst = _adsServices.GetAdsLocation(LocationAdsType.HOMEPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if (adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format(x?.Image?.Url));
                });
            }
            ViewData["AdsImages"] = ImageAdsUrls;

            ViewData["ViewSearchPost"] = viewSearchPost;
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.Count = count;
            ViewData["Posts"] = postLatestView;
            return View();
        }

        // GET: News/Details/5
    
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Error", "Home");

            var postRef = new List<Post>();

            var post = await _postSerivces.GetPostByIdAsync(id.Value);
            var postView = _mapper.Map<ViewDetailPost>(post);

            List<Ads> adsLst=  _adsServices.GetAdsLocation(LocationAdsType.AllPOSTPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if(adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format(x?.Image?.Url));
                });
            }
            ViewData["AdsImages"]  = ImageAdsUrls;
            (postRef, _) = await _postSerivces.GetPostsAsync(new FilterPost() { PageSize = 3, PageIndex = 1, TerritoriesId = postView.ProvinceId, OrderBy = new int[] { (int)PostOrderByType.OrderByUploadTimeDesc } });
            var postRefView = _mapper.Map<List<ViewCardPost>>(postRef);
            ViewData["PostRef"] = postRefView;

            return View(postView);
        }
        
        [Authorize(AuthenticationSchemes ="Customer")]
        [Authorize(Roles ="Customer,Admin")]
        public async Task<IActionResult> ListPostOfUsers_Pending()
        {
            FilterPost filterPost = new FilterPost();
            filterPost.FromDate =DateTime.Now;
            return View(filterPost);
        }

        [Authorize(AuthenticationSchemes ="Customer")]
        [Authorize(Roles ="Customer,Admin")]
        public async Task<IActionResult> ListPostOfUsers()
        {
            return View();
        }

        [Authorize(AuthenticationSchemes ="Customer")]
        [Authorize(Roles ="Customer,Admin")]
        public async Task<IActionResult> ListPostOfUsers_Data(FilterPost filterPost,string IsLoad)
        {
            int total = 0;
            IEnumerable<Post> model = null;
            filterPost.UserId = AccessControl.UserId;
            var item = _postSerivces.GetPosts(filterPost, out total);
            model = total > 0 ? item : null;
            var modelOutput = new PostOutputModel(); 
            modelOutput.lstData = item;
            modelOutput.TotalRows = total;
            modelOutput.IsReload = false;
            modelOutput.IsReload = !string.IsNullOrEmpty(IsLoad) && IsLoad != "undefined" ? bool.Parse(IsLoad) : false;
            return View(modelOutput);
        }
        public IActionResult Create()
        {
            PostRegistration post = new PostRegistration();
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
            ViewData["CategoryId"] = new SelectList(_categoriesServices.GetAll(), "CategoryId","Title");
            ViewData["PropertyId"] = new SelectList(_propertyService.GetAll(), "PropertyId","Name");
            return View(post);
        }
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
                postResult = _postSerivces.CreatePost(post,postProperty:postRes.DataProprety.ToList(),IdsImage:Ids);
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
            string message = "";
            postResult.MessageError.ForEach(message=>{ 
                message = message + "  " +message;
            });
            TempData["MessageModel"] = JsonConvert.SerializeObject(new MessageModel(){ 
                Code = postResult.Code,
                Message = message
            });
            return Json(postResult);
        }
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
                 postResult = _postSerivces.UpdatePost(id,post,postProperty:postRes.DataProprety.ToList(),IdsImage:Ids);
                
                return Json(postResult);
            }

            ViewData["CategoryId"] = new SelectList(_categoriesServices.GetAll(), "CategoryId", "CategoryId", postRes.CategoryId);
            ViewData["PropertyId"] = new SelectList(_propertyService.GetAll(), "PropertyId","Name");
            string message = "";
            postResult.MessageError.ForEach(message=>{ 
                message = message + "  " +message;
            });
            TempData["MessageModel"] = JsonConvert.SerializeObject(new MessageModel(){ 
                Code = postResult.Code,
                Message = message
            });
            return Json(postResult);
        }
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
            return RedirectToAction("ListPostOfUsers");
        }
    }
}
