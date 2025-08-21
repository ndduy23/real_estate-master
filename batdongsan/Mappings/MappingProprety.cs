using AutoMapper;
using batdongsan.Areas.Admin.Model;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Mappings
{
     public class MappingProprety : Profile
    {
        public MappingProprety()
        {
            CreateMap<PropretyCreateViewModel, Property>()
                .ForMember(x => x.PropertyId, opt => opt.MapFrom(y => y.PropertyId))
                .ForMember(x => x.Note, opt => opt.MapFrom(y => y.Note))
                .ForMember(x => x.Description, opt => opt.MapFrom(y => y.Description))
                .ForMember(x => x.Name, opt => opt.MapFrom(y => y.Name));

              CreateMap< Property,PropretyCreateViewModel>()
                .ForMember(x => x.PropertyId, opt => opt.MapFrom(y => y.PropertyId))
                .ForMember(x => x.Note, opt => opt.MapFrom(y => y.Note))
                .ForMember(x => x.Description, opt => opt.MapFrom(y => y.Description))
                .ForMember(x => x.Name, opt => opt.MapFrom(y => y.Name));
        }
    }
}
