using AutoMapper;
using batdongsan.Areas.Admin.Model;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Mappings
{
    public class MappingAds:Profile
    {
        public MappingAds()
        {
            CreateMap<AdsViewModel, Ads>()
                .ForMember(x => x.AdsId, opt => opt.MapFrom(y => y.AdsId))
                .ForMember(x => x.UserId, opt => opt.MapFrom(y => y.UserId))
                .ForMember(x => x.Note, opt => opt.MapFrom(y => y.Note))
                .ForMember(x => x.ImageId, opt => opt.MapFrom(y => y.ImageId))
                .ForMember(x => x.Description, opt => opt.MapFrom(y => y.Description))
                .ForMember(x => x.TypeLocation, opt => opt.MapFrom(y => y.TypeLocation))
                .ForMember(x => x.Title, opt => opt.MapFrom(y => y.Title))
                .ForMember(x => x.Created, opt => opt.MapFrom(y => y.CreateTime));
              CreateMap<Ads,AdsViewModel>()
                .ForMember(x => x.AdsId, opt => opt.MapFrom(y => y.AdsId))
                .ForMember(x => x.PathImages, opt => opt.MapFrom(y => y.Image.Url))
                .ForMember(x => x.ImageId, opt => opt.MapFrom(y => y.ImageId))
                .ForMember(x => x.Note, opt => opt.MapFrom(y => y.Note))
                .ForMember(x => x.CreateTime, opt => opt.MapFrom(y => y.Created))
                .ForMember(x => x.UserId, opt => opt.MapFrom(y => y.UserId))
                .ForMember(x => x.Description, opt => opt.MapFrom(y => y.Description))
                .ForMember(x => x.TypeLocation, opt => opt.MapFrom(y => y.TypeLocation))
                .ForMember(x => x.Title, opt => opt.MapFrom(y => y.Title));
        }
    }
}
