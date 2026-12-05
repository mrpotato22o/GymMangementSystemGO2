using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagementSystemG02.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystemGO2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            // DI Container
            //builder.Services.
            builder.Services.AddScoped<IPlanRepository, PlanRepository>(); 
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();


            builder.Services.AddDbContext<GymDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            // Built-in Service --> Built-in Functions
            // Libray Service --> Extension Functions (Inside The Package)

            // User-Defined Services
            // AddScoped
            // AddTransient
            // AddSingleton

            // Life Time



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
