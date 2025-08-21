using AutoMapper;
using batdongsan.Areas.Admin.Model;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Mappings
{
    public class MappingCategory: Profile
    {
        public MappingCategory()
        {
            CreateMap<CategoryViewModel, Category>()
                .ForMember(x => x.CategoryId, opt => opt.MapFrom(y => y.CategoryId))
                .ForMember(x => x.Note, opt => opt.MapFrom(y => y.Note))
                .ForMember(x => x.Description, opt => opt.MapFrom(y => y.Description))
                .ForMember(x => x.TypeId, opt => opt.MapFrom(y => y.TypeId))
                .ForMember(x => x.Title, opt => opt.MapFrom(y => y.Title))
                .ForMember(x => x.Created, opt => opt.MapFrom(y => y.CreateTime));
              CreateMap< Category,CategoryViewModel>()
                .ForMember(x => x.CategoryId, opt => opt.MapFrom(y => y.CategoryId))
                .ForMember(x => x.Note, opt => opt.MapFrom(y => y.Note))
                .ForMember(x => x.Description, opt => opt.MapFrom(y => y.Description))
                .ForMember(x => x.TypeId, opt => opt.MapFrom(y => y.TypeId))
                .ForMember(x => x.CreateTime, opt => opt.MapFrom(y => y.Created))
                .ForMember(x => x.Title, opt => opt.MapFrom(y => y.Title));
        }
    }
}
