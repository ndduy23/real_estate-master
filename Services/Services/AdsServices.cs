using Core;
using Core.Extention;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Enum;
using Services.FilterModel;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Services.Services
{
    public class AdsServices : IAdsServices
    {
       private readonly ILogger<AdsServices> logger;
        private readonly BatdongsanContext context;

        public AdsServices(ILogger<AdsServices> logger, BatdongsanContext context)
        {
            this.logger = logger;
            this.context = context;
        }

        public Ads Create(Ads entity)
        {
            try
            {
                entity.Created = DateTime.Now;
                entity.UserId  =AccessControl.UserId;
                entity.Updated = DateTime.Now;
                var objRestul = context.Ads.Add(entity);
                context.SaveChanges();
                return objRestul.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return null;
            }
        }

        public bool Delete(Ads entity)
        {
            try
            {
                var objRestul = context.Ads.Remove(entity);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return false;
            }
        }

        public IEnumerable<Ads> GetAll()
        {
           return context.Ads.ToList();
        }

        public Ads GetById(int Id)
        {
            try
            {           
                return context.Ads.Include(x=>x.Image).FirstOrDefault(x=>x.AdsId == Id);
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetList", ex);
                return null;
            }
        }

        public IEnumerable<Ads> GetList(FilterAds filter, out int TotalRows)
        {
           IEnumerable<Ads> query = context.Ads.AsQueryable();
            try
            {
                TotalRows = 0;
                if (!string.IsNullOrEmpty(filter.Name))
                    query = query.Where(x => x.Title.Contains(filter.Name)).AsQueryable();
                TotalRows = query.Count();
                query = Extention.Paging<Ads>(query, filter.PageSize, filter.PageIndex);
                return query;
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetList", ex);
                TotalRows = 0;
                return null;
            }
        }
        public List<Ads> GetAdsLocation(LocationAdsType adsType)
        {
            return context.Ads.Include(x=>x.Image).Where(x=>x.TypeLocation == (int)adsType).ToList();
        }
        public bool Update(int Id,Ads entity)
        {
            try
            {
                 var local = context.Set<Ads>()
                .Local
                .FirstOrDefault(entry => entry.AdsId.Equals(Id));
                entity.Updated = DateTime.Now;
                 if (local != null)
                {
                    // detach
                    context.Entry(local).State = EntityState.Detached;
                }
                else
                    context.Entry(entity).State = EntityState.Modified;
                context.Entry(entity).Property(x=>x.Created).IsModified = false;

                var result = context.Ads.Update(entity);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return false;
            }
        }
    }
}
