using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_.DAL;
using Microsoft.AspNetCore.Builder;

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
            var app = builder.Build();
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
