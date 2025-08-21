using Core.Models;
using Microsoft.Extensions.Logging;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Services
{
    public class ImageServices : IImageServices
    {
        private readonly  ILogger<ImageServices> logger;
        private readonly  BatdongsanContext context;
        public ImageServices(ILogger<ImageServices> _logger,BatdongsanContext _context)
        {
            logger = _logger;
            context = _context;
        }
        public Image Create(Image model)
        {
            try
            {
                model.Created = DateTime.Now;
                model.Updated = DateTime.Now;
                var result = context.Images.Add(model);
                context.SaveChanges();
                return result.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("Error Create",ex);
                return null;
            }
        }

        public IEnumerable<Image> Create(List<Image> models)
        {
            foreach (var item in models)
            {
                var result =  Create(item);
                if(result != null)
                    yield return  result;
            }
           
        }

        public bool Delete(Image model)
        {
            try
            {
                context.Images.Remove(model);
                return true; 

            }
            catch (Exception ex)
            {
                logger.LogError("Error Delete",ex);
                return false;
            }
        }

       
    }
}
