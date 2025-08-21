using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace batdongsan.Controllers
{
 
    public class TerritoriesController : Controller
    {
        private readonly ITerritoriesService _territoriesServices;

        public TerritoriesController(ITerritoriesService territoriesServices)
        {
            _territoriesServices = territoriesServices;
        }

        public IActionResult GetById(int id)
        {
            return Json(_territoriesServices.GetById(id));
        }
        public IActionResult GetAll()
        {
            return Json(_territoriesServices.GetAll());
        }

       
        public IActionResult GetParnet(int idParnet)
        {
            int totalRow = 0;
            var lst = _territoriesServices.GetAllParent(new Services.FilterModel.FilterTerritoryModel{ 
                ParentId = idParnet    
            }, out totalRow);
            return Json(lst);
        }

        // POST api/<TerritoriesController>
        [HttpGet("[action]")]
        public IActionResult GetProvincial()
        {
            int totalRow = 0;
            var lst = _territoriesServices.GetAllParent(new Services.FilterModel.FilterTerritoryModel{ 
                LevelObject = 0    
            }, out totalRow);
            return Json(lst.ToList());
        }
    }
}
