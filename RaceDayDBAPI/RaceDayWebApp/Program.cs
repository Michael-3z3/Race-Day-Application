using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using System.IO;

namespace RaceDayWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // I use a named client so controllers can call the API with its base address.
            builder.Services.AddHttpClient("RaceDayDBAPI", client =>
            {
                string apiBaseUrl = builder.Configuration["RaceDayApi:BaseUrl"]
                    ?? "https://localhost:7141/";
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            // I store the encryption keys in a shared folder so both applications can read the same cookie.
            string dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"]
                ?? Path.Combine(AppContext.BaseDirectory, "keys");
            builder.Services
                .AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
                .SetApplicationName("RaceDayApplications");

            // I use one cookie scheme in both applications.
            builder.Services.AddAuthentication("SharedCookie").AddCookie("SharedCookie", options =>
            {
                options.Cookie.Name = "RaceDayAuth";
                options.LoginPath = "/Auth/Login";
                options.AccessDeniedPath = "/Auth/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.SlidingExpiration = true;
            });

            builder.Services.AddAuthorization();

            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
            {
                app.UseHttpsRedirection();
            }
            app.UseRouting();
            // I restore the logged-in user before authorization checks run.
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
