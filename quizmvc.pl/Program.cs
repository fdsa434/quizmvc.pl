using Microsoft.EntityFrameworkCore;
using quizmvc.bl.Service;
using quizmvc.dl.Context;
using quizmvc.dl.Reposatory.products;

namespace quizmvc.pl
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<DBcontextquiz>(b =>
            { b.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                b.UseLazyLoadingProxies();
            });
            builder.Services.AddScoped<Iproductrepo, Productrepo>();
            builder.Services.AddScoped<iproductservice, productservice>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
