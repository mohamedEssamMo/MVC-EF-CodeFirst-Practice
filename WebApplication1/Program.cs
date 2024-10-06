using Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using WebApplication1.DataContext;
using WebApplication1.Models;
using WebApplication1.Repos;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IRepo<Department>,departmentRepo>();
            builder.Services.AddScoped<IRepo<Student>,StudentRepo>();
            builder.Services.AddScoped<IRepo<Course>,CourseRepo>();
            builder.Services.AddDbContext<ITIContext>(a =>
            {
                a.UseSqlServer(builder.Configuration.GetConnectionString("con1"));
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=student}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
