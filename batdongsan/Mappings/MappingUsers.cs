using AutoMapper;
using batdongsan.Areas.Admin.Model;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Mappings
{
    public class MappingUsers: Profile
    {
        public MappingUsers()
        {
            CreateMap<User,UserCreateViewModel>()
                .ForMember(x=>x.Id,otp=>otp.MapFrom(y=>y.UserId))
                .ForMember(x=>x.FullName,otp=>otp.MapFrom(y=>y.Name))
                .ForMember(x=>x.NumberPhone,otp=>otp.MapFrom(y=>y.Phone))
                .ForMember(x=>x.Password,otp=>otp.MapFrom(y=>y.Password))
                .ForMember(x=>x.UserName,otp=>otp.MapFrom(y=>y.Name))
                .ForMember(x=>x.Email,otp=>otp.MapFrom(y=>y.Email));

             CreateMap<UserCreateViewModel,User>()
                .ForMember(x=>x.UserId,otp=>otp.MapFrom(y=>y.Id))
                .ForMember(x=>x.Name,otp=>otp.MapFrom(y=>y.FullName))
                .ForMember(x=>x.Phone,otp=>otp.MapFrom(y=>y.NumberPhone))
                .ForMember(x=>x.Password,otp=>otp.MapFrom(y=>y.Password))
                .ForMember(x=>x.Email,otp=>otp.MapFrom(y=>y.Email));
             CreateMap<UserEditViewModel,User>()
                .ForMember(x=>x.UserId,otp=>otp.MapFrom(y=>y.Id))
                .ForMember(x=>x.Name,otp=>otp.MapFrom(y=>y.FullName))
                .ForMember(x=>x.Phone,otp=>otp.MapFrom(y=>y.NumberPhone))
                .ForMember(x=>x.Email,otp=>otp.MapFrom(y=>y.Email));
              CreateMap<User,UserEditViewModel>()
                .ForMember(x=>x.Id,otp=>otp.MapFrom(y=>y.UserId))
                .ForMember(x=>x.FullName,otp=>otp.MapFrom(y=>y.Name))
                .ForMember(x=>x.NumberPhone,otp=>otp.MapFrom(y=>y.Phone))
                .ForMember(x=>x.UserName,otp=>otp.MapFrom(y=>y.Name))
                .ForMember(x=>x.Email,otp=>otp.MapFrom(y=>y.Email));
        }
    }
}
