using Core.Extention;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.FilterModel;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Services.Services
{
    public class PropertyServices : IPropertyServices
    {
        private readonly ILogger<PropertyServices> logger;
        private readonly BatdongsanContext context;

        public PropertyServices(ILogger<PropertyServices> logger, BatdongsanContext context)
        {
            this.logger = logger;
            this.context = context;
        }

        public Property Create(Property entity)
        {
            try
            {
                entity.Created = DateTime.Now;
                entity.Updated = DateTime.Now;
                var objRestul = context.Properties.Add(entity);
                context.SaveChanges();
                return objRestul.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return null;
            }
        }

        public bool Delete(Property entity)
        {
            try
            {
                var objRestul = context.Properties.Remove(entity);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return false;
            }
        }

        public IEnumerable<Property> GetAll()
        {
           return context.Properties.ToList();
        }

        public Property GetById(int Id)
        {
            try
            {           
                return context.Properties.FirstOrDefault(x=>x.PropertyId == Id);
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetList", ex);
                return null;
            }
        }

        public IEnumerable<Property> GetList(FilterProprety filter, out int TotalRows)
        {
           IEnumerable<Property> query = context.Properties.AsQueryable();
            try
            {
                TotalRows = 0;
                if (!string.IsNullOrEmpty(filter.Name))
                    query = query.Where(x => x.Name.Contains(filter.Name)).AsQueryable();
                TotalRows = query.Count();
                query = Extention.Paging<Property>(query, filter.PageSize, filter.PageIndex);
                return query;
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetList", ex);
                TotalRows = 0;
                return null;
            }
        }

        public bool Update(int Id,Property entity)
        {
            try
            {
                 var local = context.Set<Property>()
                .Local
                .FirstOrDefault(entry => entry.PropertyId.Equals(Id));
                entity.Updated = DateTime.Now;
                 if (local != null)
                {
                    // detach
                    context.Entry(local).State = EntityState.Detached;
                }
                else
                    context.Entry(entity).State = EntityState.Modified;
                context.Entry(entity).Property(x=>x.Created).IsModified = false;

                var result = context.Properties.Update(entity);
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
