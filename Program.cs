using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;
using MVC_Basic_2.Services;
using MVC_Basic_2.Data;


namespace MVC_Basic_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IProductService, ProductService>();

            builder.Services.AddScoped<ICustomerService, CustomerService>();

            builder.Services.AddDbContext<MVCBasic2_DbContext>(
                option => option.UseSqlServer(connectionString));
            var app = builder.Build();
            app.UseRequestLocalization
                (new RequestLocalizationOptions().SetDefaultCulture("en-US").
                AddSupportedCultures("en-US").AddSupportedUICultures("en-US"));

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
