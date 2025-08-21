using AutoMapper;
using batdongsan.Mappings;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Utils
{
    public static class InitMapper
    {
        public static void InitializeMapper(this IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingNews());
                mc.AddProfile(new MappingPost());
                mc.AddProfile(new MappingUsers());
                mc.AddProfile(new MappingProprety());
                 mc.AddProfile(new MappingAds());
                mc.AddProfile(new MappingCategory());

            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
        }
    }
}
