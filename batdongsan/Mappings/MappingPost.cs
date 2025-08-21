using AutoMapper;
using batdongsan.ViewModel;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Mappings
{
    public class MappingPost : Profile
    {
        public MappingPost()
        {
            CreateMap<Post, ViewCardPost>()
                .ForMember(x => x.CategoryName, opt => opt.MapFrom(y => y.Category.Title))
                .ForMember(x => x.Area, opt => opt.MapFrom(y => y.Length * y.With))
				.ForMember(x => x.Address, opt => opt.MapFrom(y => y.DetailAdress))
                .ForMember(x => x.Price, opt => opt.MapFrom(y => Math.Log10(y.Price / 1000) >= 6 ? Math.Round((y.Price / 1000000 + Double.Epsilon) * 10) / 10 + " tỷ" : Math.Round((y.Price / 1000 + Double.Epsilon) * 10) / 10 + " triệu"))
                .ForMember(x => x.Image, opt => opt.MapFrom(y => (y.ImagePosts.OrderByDescending(x => x.Index).FirstOrDefault().Image.Url)));
             CreateMap<PostRegistration,Post>()
                .ForMember(x => x.DetailAdress, opt=>opt.MapFrom(x=>x.AdressDetail))
                .ForMember(x => x.Length, opt => opt.MapFrom(y => y.Length))
                .ForMember(x => x.With, opt => opt.MapFrom(y => y.With))
                .ForMember(x => x.UploadTime, opt => opt.MapFrom(y => y.UploadTime))
                .ForMember(x => x.Status, opt => opt.MapFrom(y => y.Status))
                .ForMember(x=>x.Price,opt => opt.MapFrom(y=>y.Price))
                .ForMember(x=>x.Description,opt => opt.MapFrom(y=>y.Description))
                .ForMember(x=>x.CategoryId,opt => opt.MapFrom(y=>y.CategoryId))
                .ForMember(x=>x.Floors,opt => opt.MapFrom(y=>y.Floors))
                .ForMember(x=>x.Rooms,opt => opt.MapFrom(y=>y.Rooms))
                .ForMember(x=>x.Contract,opt => opt.MapFrom(y=>y.Contract))
                .ForMember(x=>x.DirectionType,opt => opt.MapFrom(y=>y.DirectionType))
                .ForMember(x=>x.TerritoriesId,opt => opt.MapFrom(y=>y.WardId))
                .ForMember(x=>x.Title,opt => opt.MapFrom(y=>y.Title));
            CreateMap<Post,PostRegistration>()
                .ForMember(x => x.AdressDetail, opt=>opt.MapFrom(x=>x.DetailAdress))
                .ForMember(x => x.Length, opt => opt.MapFrom(y => y.Length))
                .ForMember(x => x.With, opt => opt.MapFrom(y => y.With))
                .ForMember(x => x.UploadTime, opt => opt.MapFrom(y => y.UploadTime))
                .ForMember(x => x.Status, opt => opt.MapFrom(y => y.Status))
                .ForMember(x=>x.Price,opt => opt.MapFrom(y=>y.Price))
                .ForMember(x=>x.Description,opt => opt.MapFrom(y=>y.Description))
                .ForMember(x=>x.CategoryId,opt => opt.MapFrom(y=>y.CategoryId))
                .ForMember(x=>x.Floors,opt => opt.MapFrom(y=>y.Floors))
                .ForMember(x=>x.Rooms,opt => opt.MapFrom(y=>y.Rooms))
                .ForMember(x=>x.Contract,opt => opt.MapFrom(y=>y.Contract))
                .ForMember(x=>x.DirectionType,opt => opt.MapFrom(y=>y.DirectionType))
                .ForMember(x=>x.WardId,opt => opt.MapFrom(y=>y.TerritoriesId))
                .ForMember(x=>x.Title,opt => opt.MapFrom(y=>y.Title))
                .ForMember(x=>x.Images,opt => opt.MapFrom(y=>y.ImagePosts.Select(x=>x.Image)))
                .ForMember(x=>x.DataProprety,opt => opt.MapFrom(y=>y.PostProperties));
            CreateMap<Post, ViewDetailPost>()
                .ForMember(x => x.Images, opt => opt.MapFrom(y => y.ImagePosts.Select(z => z.Image)))
                .ForMember(x => x.HashtagPost, opt => opt.MapFrom(y => y.HashtagPost.Select(z => z.Hashtag)))
                .ForMember(x => x.Properties, opt => opt.MapFrom(y => y.PostProperties))
                .ForMember(x => x.Area, opt => opt.MapFrom(y => y.Length * y.With))
                .ForMember(x => x.AddressDetail, opt => opt.MapFrom(y => y.DetailAdress))
                .ForMember(x => x.Price, opt => opt.MapFrom(y => Math.Log10(y.Price/1000) >= 6 ? Math.Round((y.Price / 1000000 + Double.Epsilon) * 10) / 10 + " tỷ" : Math.Round((y.Price / 1000 + Double.Epsilon) * 10) / 10 + " triệu"));

        }
    }
}
