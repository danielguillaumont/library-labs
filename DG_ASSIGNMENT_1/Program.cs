using DG_ASSIGNMENT_1.Data;
using Microsoft.EntityFrameworkCore;

namespace DG_ASSIGNMENT_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Session services (in-memory)
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            // Database context
            builder.Services.AddDbContext<LibraryContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("LibraryDbConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // Enable session
            app.UseSession();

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