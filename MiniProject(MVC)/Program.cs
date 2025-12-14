using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_.DAL;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;

namespace MiniProject_MVC_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });

            builder.Services.AddIdentity<Models.AppUser, Microsoft.AspNetCore.Identity.IdentityRole>(opt =>
            {
                opt.Password.RequiredLength = 8;
                opt.Password.RequireNonAlphanumeric = false;

                opt.User.RequireUniqueEmail = true;

                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
            }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

            var app = builder.Build();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseStaticFiles();
            app.MapControllerRoute(
                "area",
                "{area:exists}/{controller=home}/{action=Index}/{id?}");

            app.MapControllerRoute
                (
                name: "default",
                pattern: "{controller=home}/{action=Index}/{id?}"
                );

            app.Run();
        }
    }
}
