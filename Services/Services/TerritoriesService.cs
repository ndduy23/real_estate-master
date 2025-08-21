using Core.Helper;
using Core.Models;
using Microsoft.Extensions.Logging;
using Services.FilterModel;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Services.Services
{
    public class TerritoriesService : ITerritoriesService
    {
        private readonly  ILogger<TerritoriesService> logger;
        private readonly  BatdongsanContext _context;
        public TerritoriesService(ILogger<TerritoriesService> _logger,BatdongsanContext context)
        {
            logger = _logger;
            _context = context;
        }
        public Territories Create(Territories territories)
        {
            var info = new Territories()
            {
                RegionId = territories.RegionId.HasValue ? territories.RegionId.Value : new byte?(),

                Code = !string.IsNullOrEmpty(territories.Code) ? territories.Code : string.Empty,
                Name = !string.IsNullOrEmpty(territories.Name) ? territories.Name : string.Empty,
                Parent = territories.Parent.HasValue ? territories.Parent.Value : new int?(),
                Order = territories.Order.HasValue ? territories.Order.Value : new int?(),
                Slug = !string.IsNullOrEmpty(territories.Slug) ? territories.Slug : string.Empty,
                Status = territories.Status,

                CreatedBy = territories.CreatedBy,
                UpdatedBy = territories.UpdatedBy,

                CreatedTime = DateTime.Now,
                UpdatedTime = DateTime.Now
            };

            try
            {
                _context.Territories.Add(info);
                _context.SaveChanges();

            }
            catch (Exception ex)
            {
                logger.LogError("Territories Create error", ex);
                return new Territories();
            }
            return info;
        }

        public bool Delete(int id)
        {
            bool check = false;
            var item = _context.Territories.Where(x => x.Deleted == Ults.IsNotDeleted && x.TerritoriesID == id).FirstOrDefault();

            if (item == null) throw new NullReferenceException("code: " + item);
            if (item != null)
            {
                item.Deleted = Ults.Deleted;
                try
                {
                    _context.SaveChanges();
                    check = true;
                }
                catch (Exception ex)
                {
                    logger.LogError("Error Delete", ex);
                    return false;
                }
            }
            return check;
        }

        public bool Edit(Territories territories)
        {
            bool check = false;
            var item = _context.Territories.Where(x => x.Deleted == Ults.IsNotDeleted && x.TerritoriesID == territories.TerritoriesID).FirstOrDefault();

            if (item == null) throw new NullReferenceException("code: " + item);

            if (item != null)
            {
                item.RegionId = territories.RegionId.HasValue ? territories.RegionId.Value : new byte?();
                item.Name = !string.IsNullOrEmpty(territories.Name) ? territories.Name : string.Empty;
                item.Code = !string.IsNullOrEmpty(territories.Code) ? territories.Code : string.Empty;
                item.Parent = territories.Parent.HasValue ? territories.Parent.Value : 0;
                item.Order = territories.Order.HasValue ? territories.Order.Value : new int?();
                item.Slug = !string.IsNullOrEmpty(territories.Slug) ? territories.Slug : string.Empty;
                item.Status = territories.Status;

                item.UpdatedBy = territories.UpdatedBy;
                item.UpdatedTime = DateTime.Now;
                try
                {
                    _context.SaveChanges();
                    check = true;
                }
                catch (Exception ex)
                {
                    logger.LogError("Error Edit", ex);
                    return false;
                }
            }
            return check;
        }

        public string GetAdressDetail(int Id)
        {
            string adress = "";
            var ward = GetById(Id);
            var district = new Territories();
            var provin = new Territories();
            if(ward != null)
            {
                adress =adress + ward.Name + ",";
                district =  GetById(ward.Parent.Value);
            }    
            if(district!= null)
            {
                adress =adress + district.Name + ",";;
                provin =  GetById(district.Parent.Value);
            }
            if(provin != null)
                adress =adress + provin.Name + ",";
            return adress.TrimEnd(',');

        }

        public List<Territories> GetAll()
        {
            List<Territories> result = new List<Territories>();
            try
            {
                    var data = _context.Territories.Where(x => x.Deleted == Ults.IsNotDeleted).OrderByDescending(x => x.UpdatedTime).ToList();
                    if (data?.Count > 0)
                    {
                        result = data;
                    }
            }
            catch (Exception ex)
            {
                    logger.LogError("Error GetAll", ex);
            }

            return result;
        }

        public IEnumerable<Territories> GetAllFilter(TerritoriesFilter modelInput, out int totalItem)
        {
            
            IEnumerable<Territories> itemPage = null;
            var item = _context.Territories.Where(x => x.Deleted == Ults.IsNotDeleted).OrderByDescending(x => x.UpdatedTime).AsEnumerable();

            if (!string.IsNullOrEmpty(modelInput.Name))
            {
                item = item.Where(x => x.Name.ToLower().Contains(modelInput.Name.ToLower())).AsEnumerable();
            }
            if (modelInput.StatusId.HasValue)
            {
                item = item.Where(x => x.Status == modelInput.StatusId.Value).AsEnumerable();
            }

            if (modelInput.PageIndex != 0 && modelInput.PageSize  != 0)
            {
                itemPage = item.Skip((modelInput.PageIndex - 1) * modelInput.PageSize).Take(modelInput.PageSize);
            }
            else
            {
                itemPage = item;
            }

            totalItem = item.Count();

            return itemPage;
        }

        public IEnumerable<Territories> GetAllParent(FilterTerritoryModel modelInput, out int totalItem)
        {
            IEnumerable<Territories> itemPage = null;
            var item = _context.Territories.Where(x => x.Deleted == Ults.IsNotDeleted).OrderByDescending(x => x.UpdatedTime).AsEnumerable();

            if (!string.IsNullOrEmpty(modelInput.Name))
            {
                item = item.Where(x => x.Name.ToLower().Contains(modelInput.Name.ToLower())).AsEnumerable();
            }
            if (modelInput.ParentId.HasValue)
            {
                if(modelInput.ParentId.Value != 0) item = item.Where(x => x.Parent != 0 && x.Parent == modelInput.ParentId.Value).AsEnumerable();
                else item = item.Where(x => x.Parent == 0).AsEnumerable();
            }
            else item = item.Where(x => x.Parent == 0).AsEnumerable();

            if (modelInput.StatusId.HasValue)
            {
                item = item.Where(x => x.Status == modelInput.StatusId.Value).AsEnumerable();
            }

            if (modelInput.PageIndex.HasValue && modelInput.PageSize.HasValue)
            {
                itemPage = item.Skip((modelInput.PageIndex.Value - 1) * modelInput.PageSize.Value).Take(modelInput.PageSize.Value);
            }
            else
            {
                itemPage = item;
            }

            totalItem = item.Count();

            return itemPage;
        }

        public Territories GetById(int id)
        {
            var _item = _context.Territories.Where(x => x.Deleted == Ults.IsNotDeleted && x.TerritoriesID == id).FirstOrDefault();
            return _item;
        }
    }
}
