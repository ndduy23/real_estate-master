using Core;
using Core.Extention;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using Services.FilterModel;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class NewsServices : INewsServices
    {
        BatdongsanContext _dbContext;

        public NewsServices(BatdongsanContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(List<News>, int)> GetNewsAsync(FilterNews filter)
            {
            List<News> response = new List<News>();
            int TotalRows = 0;

            try
            {
                var query = _dbContext.News.AsQueryable();
                if (!string.IsNullOrWhiteSpace(filter.Titile))
                    query = query.Where(x => x.Title.Contains(filter.Titile)).AsQueryable();

                if (filter.CategoryId > 0)
                    query = query.Where(x => x.CategoryId == filter.CategoryId);

                TotalRows = await query.CountAsync();


                if (TotalRows != 0)
                {
                    query = query.Include(x => x.Category).Include(x => x.Image);

                    query = query.Take(filter.PageSize).Skip((filter.PageIndex - 1) * filter.PageSize);

                    if (!string.IsNullOrWhiteSpace(filter.OrderBy))
                    {
                        PropertyDescriptor prop = TypeDescriptor.GetProperties(typeof(News)).Find(filter.OrderBy, true);
                        if(prop != null)
                        {
                            if (filter.IsOrderByDescending)
                            {
                                query = query.OrderByDescending(x => x.UploadTime);
                            }
                            else
                            {
                                query = query.OrderBy(x => x.UploadTime);
                            }
                        }
                    }
                    
                    response = await query.ToListAsync();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }

            return (response, TotalRows);
        }

        public async Task<News> GetNewsByIdAsync(int id)
        {
            News res = null;

            try
            {
                res = await _dbContext.News.Include(x => x.Category).Include(x => x.Image).Where(x => x.NewsId == id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return res;
        }

        public async Task<News> UpdateAsync(int id, News news)
        {
            try
            {
                var newsOld = _dbContext.News.FirstOrDefault(x => x.NewsId == id);

                if(newsOld != null)
                {
                    newsOld.CategoryId = news.CategoryId;
                    newsOld.Body = news.Body;
                    newsOld.Description = news.Description;
                    newsOld.HashtagNews = news.HashtagNews;
                    newsOld.ImageId = news.ImageId;
                    newsOld.Order = news.Order;
                    newsOld.Title = news.Title;
                    newsOld.Updated = DateTime.Now;

                    await _dbContext.SaveChangesAsync();
                }

                return newsOld;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<News> CreateAsync(News news)
        {
            try
            {
                news.Updated = DateTime.Now;
                news.Created = DateTime.Now;
                news.UploadTime = DateTime.Now;
                news.UserId = AccessControl.UserId;
                news.Status = 1;
                var objRestul = await _dbContext.News.AddAsync(news);
                await _dbContext.SaveChangesAsync();
                return objRestul.Entity;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
