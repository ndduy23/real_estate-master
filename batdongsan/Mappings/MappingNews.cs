using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Models;
using AutoMapper;
using batdongsan.ViewModel;

namespace batdongsan.Mappings
{
    public class MappingNews : Profile
    {
        public MappingNews()
        {
            CreateMap<News, ViewCardNews>()
                .ForMember(x => x.CategoryName, opt => opt.MapFrom(y => y.Category.Title))
                .ForMember(x => x.Thumbnail, opt => opt.MapFrom(y => y.Image.Url));

            CreateMap<News, ViewDetailNews>()
                .ForMember(x => x.CategoryName, opt => opt.MapFrom(y => y.Category.Title));

            CreateMap<News, ViewEditNews>();

            CreateMap<ViewEditNews, News>();
        }
    }
}
