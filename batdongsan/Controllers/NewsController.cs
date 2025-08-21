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

namespace batdongsan.Controllers
{
    public class NewsController : Controller
    {
        private readonly INewsServices _newsServices;
        private readonly IMapper _mapper;
        private readonly IAdsServices _adsServices;
        private readonly ICategoriesServices _categoriesServices;

        public NewsController(IMapper mapper, INewsServices newsServices, IAdsServices adsServices, ICategoriesServices categoriesServices)
        {
            _newsServices = newsServices;
            _mapper = mapper;
            _adsServices = adsServices;
            _categoriesServices = categoriesServices;
        }

        // GET: News
        public async Task<IActionResult> Index(int page = 1, int count = 10)
        {
            count = count >= 25 || count <= 0 ? 25 : count;
            page = page <= 0 ? 1 : page;
            var newsLatestView = new List<ViewCardNews>();
            var newsHighLightView = new List<ViewCardNews>();
            int total = 1;

            if(page == 1)
            {
                var newsHighLight = new List<News>();
                (newsHighLight, _) = await _newsServices.GetNewsAsync(new FilterNews() { PageSize = 4, PageIndex = 1, OrderBy = nameof(News.Order) });
                newsHighLightView = _mapper.Map<List<ViewCardNews>>(newsHighLight);
            }

            var newsLatest = new List<News>();
            (newsLatest, total) = await _newsServices.GetNewsAsync(new FilterNews() { PageSize = count, PageIndex = page, OrderBy = nameof(News.UploadTime) });
            newsLatestView = _mapper.Map<List<ViewCardNews>>(newsLatest);

            List<Ads> adsLst = _adsServices.GetAdsLocation(LocationAdsType.HOMEPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if (adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format("/Upload/{0}", x?.Image?.Name));
                });
            }
            ViewData["AdsImages"] = ImageAdsUrls;

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.Count = count;

            ViewData["NewLatest"] = newsLatestView;
            ViewData["NewsHighLight"] = newsHighLightView;
            return View();
        }

        public async Task<IActionResult> Category(int id, int page = 1, int count = 10)
        {
            count = count >= 25 || count <= 0 ? 25 : count;
            page = page <= 0 ? 1 : page;
            var lstNews = new List<News>();
            int total = 1;

            (lstNews, total) = await _newsServices.GetNewsAsync(new FilterNews() { CategoryId = id, PageSize = count, PageIndex = page, OrderBy = nameof(News.UploadTime) });

            var newsLatestView = _mapper.Map<List<ViewCardNews>>(lstNews);

            List<Ads> adsLst = _adsServices.GetAdsLocation(LocationAdsType.HOMEPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if (adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format("/Upload/{0}", x?.Image?.Name));
                });
            }
            ViewData["AdsImages"] = ImageAdsUrls;

            var category = _categoriesServices.GetById(id);
            ViewBag.Title = category != null ? category.Title : "";

            ViewData["News"] = newsLatestView;
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.Count = count;

            return View();
        }

        public async Task<IActionResult> Search(string q, int page = 1, int count = 10)
        {
            count = count >= 25 || count <= 0 ? 25 : count;
            page = page <= 0 ? 1 : page;

            if (string.IsNullOrWhiteSpace(q))
                return RedirectToAction("Error", "Home");

            
            var lstNews = new List<News>();
            int total = 1;

            (lstNews, total) = await _newsServices.GetNewsAsync(new FilterNews() { Titile = q, PageSize = count, PageIndex = page, OrderBy = nameof(News.UploadTime) });

            var newsLatestView = _mapper.Map<List<ViewCardNews>>(lstNews);
            ViewData["NewLatest"] = newsLatestView;

            List<Ads> adsLst = _adsServices.GetAdsLocation(LocationAdsType.HOMEPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if (adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format("/Upload/{0}", x?.Image?.Name));
                });
            }
            ViewData["AdsImages"] = ImageAdsUrls;

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.Count = count;
            ViewBag.Query = q;

            return View();
        }

        // GET: News/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Error", "Home");
            var news = await _newsServices.GetNewsByIdAsync(id.Value);
            var newsViews = _mapper.Map<ViewDetailNews>(news);
            List<Ads> adsLst = _adsServices.GetAdsLocation(LocationAdsType.HOMEPAGE);
            List<string> ImageAdsUrls = new List<string>();
            if (adsLst != null)
            {
                adsLst.ForEach(x =>
                {
                    ImageAdsUrls.Add(string.Format("/Upload/{0}", x?.Image?.Name));
                });
            }
            ViewData["AdsImages"] = ImageAdsUrls;
            //var lstRefNews = _newsServices.GetNewsByCategoryAsync(news.CategoryId, 1, 3);
            //var lstRefNewsView = _mapper.Map<List<ViewCardNews>>(lstRefNews);
            //ViewData["RefNews"] = lstRefNewsView;
            return View(newsViews);
        }
    }
}
