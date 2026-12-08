using Microsoft.EntityFrameworkCore;
using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Services;
using Swashbuckle.AspNetCore;
using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using RaceDayDBAPI.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using System.IO;

namespace RaceDayDBAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Use the same cookie settings as the web application.
            string dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"]
                ?? Path.Combine(AppContext.BaseDirectory, "keys");
            builder.Services
                .AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
                .SetApplicationName("RaceDayApplications");

            builder.Services.AddAuthentication("SharedCookie").AddCookie("SharedCookie", options =>
            {
                options.Cookie.Name = "RaceDayAuth";
                options.LoginPath = "/auth/Login"; // Path to the login page
                options.AccessDeniedPath = "/auth/denied"; // Path to the access denied page
                options.LogoutPath = "/auth/logout"; // Path to the logout page
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Cookie expiration time
                options.SlidingExpiration = true; // Enable sliding expiration

                // For API endpoints return 401/403 instead of redirecting to login page
                options.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = ctx =>
                    {
                        if (ctx.Request.Path.StartsWithSegments("/api"))
                        {
                            ctx.Response.StatusCode = Microsoft.AspNetCore.Http.StatusCodes.Status401Unauthorized;
                            return System.Threading.Tasks.Task.CompletedTask;
                        }
                        ctx.Response.Redirect(ctx.RedirectUri);
                        return System.Threading.Tasks.Task.CompletedTask;
                    },
                    OnRedirectToAccessDenied = ctx =>
                    {
                        if (ctx.Request.Path.StartsWithSegments("/api"))
                        {
                            ctx.Response.StatusCode = Microsoft.AspNetCore.Http.StatusCodes.Status403Forbidden;
                            return System.Threading.Tasks.Task.CompletedTask;
                        }
                        ctx.Response.Redirect(ctx.RedirectUri);
                        return System.Threading.Tasks.Task.CompletedTask;
                    }
                };
            });

            // Add services to the container.
            // Configure JSON options so enum values can be sent as strings (e.g. "Organiser")
            builder.Services.AddControllers()
                .AddJsonOptions(opts =>
                {
                    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            //Register EF Core with SQL Server:
            builder.Services.AddDbContext<RaceDayDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("RaceDayDBConnection"));
            });

            // Register services with dependency injection
            builder.Services.AddScoped<IEventService, EventService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IOrganiserService, OrganiserService>();
            builder.Services.AddScoped<IParticipantService, ParticipantService>();
            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<IEventCategoriesService, EventCategoriesService>();
            builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IResultService, ResultService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IEventBannerService, EventBannerService>();
             builder.Services.AddScoped<IProfilePictureService, ProfilePictureService>();

            //adding swagger:
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
            {
                app.UseHttpsRedirection();
            }

            // Ensuring authentication runs before authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // DEV ONLY: One-time seed - creates admin user "Michael" with password "Michael123." if it does not exist.
            // I will Remove block before deploying to production.
            using (IServiceScope scope = app.Services.CreateScope())
            {
                RaceDayDbContext db = scope.ServiceProvider.GetRequiredService<RaceDayDbContext>();
                if (!db.Users.Any(u => u.UserName == "Michael"))
                {
                    PasswordHasher<Users> hasher = new PasswordHasher<Users>();
                    Users admin = new Users
                    {
                        UserName = "Michael",
                        Role = UserRole.Admin
                    };
                    admin.PasswordHash = hasher.HashPassword(admin, "Michael123.");
                    db.Users.Add(admin);
                    db.SaveChanges();
                }
            }


            app.MapControllers();
            app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

            app.Run();
        }
    }
}
