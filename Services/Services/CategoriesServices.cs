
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
using System.Threading.Tasks;

namespace Services.Services
{
    public class CategoriesServices : ICategoriesServices
    {
        private readonly  ILogger<CategoriesServices> logger;
        private readonly  BatdongsanContext context;
        public CategoriesServices(ILogger<CategoriesServices> _logger,BatdongsanContext _context)
        {
            logger = _logger;
            context = _context;
        }

        public Category Create(Category entity)
        {
            try
            {
                entity.Created = DateTime.Now;
                entity.Updated = DateTime.Now;
                var objRestul = context.Categories.Add(entity);
                context.SaveChanges();
                return objRestul.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return null;
            }
        }

        public bool Delete(Category entity)
        {
            try
            {
                var objRestul = context.Categories.Remove(entity);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return false;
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

        public IEnumerable<Category> GetAll()
        {
            return context.Categories;
        }
        public Category GetById(int Id)
        {
            try
            {           
                return context.Categories.FirstOrDefault(x=>x.CategoryId == Id);
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetList", ex);
                return null;
            }
        }

        public async Task<List<Category>> GetByTypeAsync(CategoryType type)
        {
            return await context.Categories.Where(x => x.TypeId == (int)type).ToListAsync();
        }

        public IEnumerable<Category> GetList(FilterCategory filter, out int TotalRows)
        {
           IEnumerable<Category> query = context.Categories.AsQueryable();
            try
            {
                TotalRows = 0;
                if (!string.IsNullOrEmpty(filter.Name))
                    query = query.Where(x => x.Title.Contains(filter.Name)).AsQueryable();
                TotalRows = query.Count();
                query = Extention.Paging<Category>(query, filter.PageSize, filter.PageIndex);
                return query;
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetList", ex);
                TotalRows = 0;
                return null;
            }
        }

     
        public bool Update(int Id,Category entity)
        {
            try
            {
                 var local = context.Set<Category>()
                .Local
                .FirstOrDefault(entry => entry.CategoryId.Equals(Id));
                entity.Updated = DateTime.Now;
                 if (local != null)
                {
                    // detach
                    context.Entry(local).State = EntityState.Detached;
                }
                else
                    context.Entry(entity).State = EntityState.Modified;
                context.Entry(entity).Property(x=>x.Created).IsModified = false;

                var result = context.Categories.Update(entity);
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
