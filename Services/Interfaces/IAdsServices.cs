using Core.Models;
using Services.Enum;
using Services.FilterModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IAdsServices
    {
        public IEnumerable<Ads> GetAll();
        Ads GetById(int Id);
        public List<Ads> GetAdsLocation(LocationAdsType adsType);
        bool Delete(Ads entity);
        IEnumerable<Ads>  GetList(FilterAds filter,out int TotalRows);
        Ads Create(Ads entity);
        bool Update(int Id,Ads entity);
    }
}
