using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using RaceDayDBAPI.Data;
using Microsoft.AspNetCore.Identity;
using RaceDayDBAPI.Models;
using System;

namespace RaceDayDBAPI.Tests.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the app's DbContext registration
                // This ensures tests use an isolated in-memory database instead of the real SQL Server
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<RaceDayDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                // Add in-memory database for tests
                // Using InMemory keeps tests fast and isolated
                services.AddDbContext<RaceDayDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb");
                });

                // Build the service provider to create a scope for seeding
                // Seed minimal entities so tests can rely on predictable data
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<RaceDayDbContext>();

                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();

                    // Seed users (admin, organiser, participant)
                    var hasher = new PasswordHasher<Users>();

                    Users admin = new Users { UserName = "admin01", Role = UserRole.Admin };
                    admin.PasswordHash = hasher.HashPassword(admin, "adminpass");
                    Users org = new Users { UserName = "org01", Role = UserRole.Organiser };
                    org.PasswordHash = hasher.HashPassword(org, "orgpass");
                    Users part = new Users { UserName = "part01", Role = UserRole.Participant };
                    part.PasswordHash = hasher.HashPassword(part, "partpass");

                    db.Users.AddRange(admin, org, part);
                    db.SaveChanges();

                    // Seed an organiser record for org user
                    // Organiser.UserId links to the Users table to represent ownership
                    Organiser organiser = new Organiser
                    {
                        UserId = org.UserId,
                        FirstName = "Org",
                        Surname = "One",
                        PhoneNumber = "000",
                        CompanyName = "OrgCo",
                        Email = "org@example.com"
                    };
                    db.Organisers.Add(organiser);
                    db.SaveChanges();

                    // Seed a category
                    Category category = new Category
                    {
                        CategoryName = "Open",
                        TransportType = TransportType.FootRace
                    };
                    db.Categories.Add(category);
                    db.SaveChanges();

                    // Seed an event owned by the organiser
                    // Event.OrganiserId establishes ownership for authorisation checks
                    Event ev = new Event
                    {
                        OrganiserId = organiser.OrganiserId,
                        EventName = "Seed Event",
                        Description = "seed",
                        EventDate = DateTime.UtcNow
                    };
                    db.Events.Add(ev);
                    db.SaveChanges();

                    // Seed EventCategories linking event and category
                    // This represents the available categories for an event
                    EventCategories ec = new EventCategories
                    {
                        EventId = ev.EventId,
                        CategoryId = category.CategoryId,
                        DateOfCreation = DateTime.UtcNow
                    };
                    db.EventCategories.Add(ec);
                    db.SaveChanges();

                    // Seed participant linked to part user
                    // Participant.UserId links to Users to allow owner checks
                    Participant participant = new Participant
                    {
                        UserId = part.UserId,
                        FirstName = "Part",
                        Surname = "One",
                        PhoneNumber = "111",
                        Email = "part@example.com",
                        Gender = Gender.M
                    };
                    db.Participants.Add(participant);
                    db.SaveChanges();
                }
            });
        }
    }
}
