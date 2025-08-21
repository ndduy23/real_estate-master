using batdongsan.Auth;
using batdongsan.Utils;
using Core;
using Core.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace batdongsan
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            var serviceProvider = services.BuildServiceProvider();
            services.AddRazorPages();
            //here is where you set you accessor
            var accessor = serviceProvider.GetService<IHttpContextAccessor>();
            AccessControl.SetHttpContextAccessor(accessor);
            services.AddDbContext<BatdongsanContext>(options => options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.InitializeMapper();
            services.InitializeServices();
            //services.AddControllersWithViews();

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddAuthentication(CookieAuthenticationSchemeAreas.AdminCookie).
            AddCookie(CookieAuthenticationSchemeAreas.AdminCookie, o =>
            {
                o.LoginPath = new PathString("/Admin/Users/Login");
                o.AccessDeniedPath = new PathString("/ErrorPage/Page401Admin");
            });

            services.AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = CookieAuthenticationSchemeAreas.CustomerCookie;
            })
            .AddCookie(CookieAuthenticationSchemeAreas.CustomerCookie, o =>
            {
                o.LoginPath = new PathString("/Home/Index");
                o.AccessDeniedPath = new PathString("/ErrorPage/Page401");
            });

            services.AddControllersWithViews(x => x.SuppressAsyncSuffixInActionNames = false)
                .AddNewtonsoftJson(JsonOptions)
                .AddRazorRuntimeCompilation();
        }
        private void JsonOptions(MvcNewtonsoftJsonOptions options)
        {
            options.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
            options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();



            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapAreaControllerRoute(
                   name: "Admin",
                   areaName: "Admin",
                   pattern: "{area}/{controller=Users}/{action=Index}/{id?}");
            });
        }

    }
}
