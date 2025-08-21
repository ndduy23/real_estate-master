using AutoMapper;
using batdongsan.ViewModel;
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Services.Enum;
using Services.FilterModel;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMapper _mapper;
        private readonly INewsServices _newsServices;
        private readonly IAdsServices _adsServices;
        private readonly IPostSerivces _postSerivces;
        private readonly ICategoriesServices _categoriesServices;

        public HomeController(ILogger<HomeController> logger, 
            IAdsServices adsServices,
            IMapper mapper, INewsServices newsServices, IPostSerivces postServices, ICategoriesServices categoriesServices)
        {
            _logger = logger;
            _mapper = mapper;
            _newsServices = newsServices;
            _postSerivces = postServices;
            _adsServices = adsServices;
            _categoriesServices = categoriesServices;
        }

        public async Task<IActionResult> Index()
        {
            
            var news = new List<News>();
            var posts = new List<Post>();
            (news, _) = await _newsServices.GetNewsAsync(new FilterNews() { PageSize = 10, PageIndex = 1, OrderBy = nameof(News.UploadTime) });
            (posts, _) = await _postSerivces.GetPostsAsync(new FilterPost() { PageSize = 10, PageIndex = 1, OrderBy = new int[] { (int)PostOrderByType.OrderByUploadTimeDesc } });
            var category = await _categoriesServices.GetByTypeAsync(CategoryType.Post);
            ViewData["News"] = _mapper.Map<List<ViewCardNews>>(news);
            ViewData["Post"] = _mapper.Map<List<ViewCardPost>>(posts);
            ViewData["Search"] = new ViewSearchPost() { Category = category };
            List<Ads> adsLst=  _adsServices.GetAdsLocation(LocationAdsType.HOMEPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if(adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format("/Upload/Posts/{0}",x?.Image?.Name));
                });
            }
            ViewData["AdsImages"]  = ImageAdsUrls;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
