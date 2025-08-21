using Microsoft.Extensions.DependencyInjection;
using Services.Interfaces;
using Services.OutputModel;
using Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace batdongsan.Utils
{
    public static class InitServices
    {
        public static void InitializeServices(this IServiceCollection services)
        {
            services.AddScoped<ITerritoriesService, TerritoriesService>();
            services.AddScoped<IPropertyServices, PropertyServices>();
            services.AddScoped<IUserServices, UserService>();
            services.AddScoped<IImageServices, ImageServices>();
            services.AddScoped<IPostSerivces, PostSerivces>();
            services.AddScoped<Services.Interfaces.ICategoriesServices, CategoriesServices>();
            services.AddScoped<INewsServices, NewsServices>();
            services.AddScoped<IAdsServices,AdsServices>();
            services.AddScoped<IPostSerivces, PostSerivces>();
            services.AddScoped<IUserServices, UserService>();
        }
    }
}
