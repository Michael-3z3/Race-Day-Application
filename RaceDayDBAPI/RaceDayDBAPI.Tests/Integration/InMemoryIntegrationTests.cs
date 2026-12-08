using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;
using RaceDayDBAPI.Data;
using RaceDayDBAPI.Models;
using RaceDayDBAPI.DTOs;
using RaceDayDBAPI.Controllers;
using RaceDayDBAPI.Services;

namespace RaceDayDBAPI.Tests.Integration

{
    public class InMemoryIntegrationTests
    {
        private RaceDayDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<RaceDayDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new RaceDayDbContext(options);
        }

        [Fact]
        // Test pattern: Arrange (create in-memory db + controller), Act (call Register), Assert (DB contains new user)
        public async Task Register_Adds_User_To_Database()
        {
            string db = Guid.NewGuid().ToString();
            using RaceDayDbContext context = CreateContext(db);

            var controller = new AuthController(context);

            UserDTO dto = new UserDTO { UserName = "newuser", Password = "pass", Role = UserRole.Participant };

            IActionResult result = await controller.Register(dto);

            // assert OK result
            Assert.IsType<OkObjectResult>(result);

            // verify user exists in DB
            Users? created = await context.Users.FirstOrDefaultAsync(u => u.UserName == "newuser");
            Assert.NotNull(created);
            Assert.Equal(UserRole.Participant, created.Role);
        }

        [Fact]
        // This test verifies that the Login flow attempts to sign in the user. It uses a mocked IAuthenticationService
        // so we can verify SignInAsync is invoked without needing an HTTP server.
        public async Task Login_Valid_Credentials_Calls_SignIn()
        {
            string db = Guid.NewGuid().ToString();
            using RaceDayDbContext context = CreateContext(db);

            // seed user with hashed password
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Users>();
            Users user = new Users { UserName = "u1", Role = UserRole.Participant };
            user.PasswordHash = hasher.HashPassword(user, "p1");
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var controller = new AuthController(context);

            // mock authentication service to capture SignInAsync call
            var authServiceMock = new Mock<IAuthenticationService>();
            authServiceMock.Setup(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<System.Security.Claims.ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
            services.AddSingleton(authServiceMock.Object);
            var serviceProvider = services.BuildServiceProvider();

            DefaultHttpContext httpContext = new DefaultHttpContext();
            httpContext.RequestServices = serviceProvider;
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

            var login = new DTOs.LoginDTO { Username = "u1", Password = "p1" };
            IActionResult action = await controller.Login(login);

            Assert.IsType<OkObjectResult>(action);
            authServiceMock.Verify(a => a.SignInAsync(It.IsAny<HttpContext>(), It.IsAny<string>(), It.IsAny<System.Security.Claims.ClaimsPrincipal>(), It.IsAny<AuthenticationProperties>()), Times.Once);
        }

        [Fact]
        // Verifies Organiser role can update and delete their own event. We set ControllerContext.User with organiser claims.
        public async Task Organiser_Can_Update_And_Delete_Own_Event()
        {
            string db = Guid.NewGuid().ToString();
            using RaceDayDbContext context = CreateContext(db);

            // seed user and organiser and event
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Users>();
            Users orgUser = new Users { UserName = "orgx", Role = UserRole.Organiser };
            orgUser.PasswordHash = hasher.HashPassword(orgUser, "p");
            context.Users.Add(orgUser);
            await context.SaveChangesAsync();

            Organiser organiser = new Organiser { UserId = orgUser.UserId, FirstName = "A", Surname = "B", PhoneNumber = "1", CompanyName = "C", Email = "e@x.com" };
            context.Organisers.Add(organiser);
            await context.SaveChangesAsync();

            Event ev = new Event { OrganiserId = organiser.OrganiserId, EventName = "E1", Description = "d", EventDate = DateTime.UtcNow };
            context.Events.Add(ev);
            await context.SaveChangesAsync();

            // prepare services and controller
            var eventService = new EventService(context);
            var organiserService = new OrganiserService(context);
            var controller = new RaceDayDBAPI.Controllers.EventController(eventService, organiserService);

            // set HttpContext user to organiser
            var identity = new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, orgUser.UserId.ToString()), new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Organiser") }, "test");
            controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = new System.Security.Claims.ClaimsPrincipal(identity) } };

            // update
            ev.Description = "updated";
            EventUpdateDTO updateDto = new EventUpdateDTO
            {
                EventName = ev.EventName,
                Description = ev.Description,
                EventDate = ev.EventDate,
                CategoryIds = new List<int>()
            };
            ActionResult<RaceDayDBAPI.Models.Event> updateResult = await controller.UpdateEvent(ev.EventId, updateDto);
            Assert.IsType<OkObjectResult>(updateResult.Result);

            // delete
            ActionResult<bool> deleteResult = await controller.DeleteEvent(ev.EventId);
            Assert.IsType<OkObjectResult>(deleteResult.Result);
        }

        [Fact]
        public async Task Event_Update_Adds_Selected_Category()
        {
            string db = Guid.NewGuid().ToString();
            using RaceDayDbContext context = CreateContext(db);

            Organiser organiser = new Organiser
            {
                UserId = 1,
                FirstName = "A",
                Surname = "B",
                PhoneNumber = "1",
                CompanyName = "C",
                Email = "e@x.com"
            };
            context.Organisers.Add(organiser);
            Category category = new Category { CategoryName = "Cycling", TransportType = TransportType.BikeRace };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            Event eventItem = new Event
            {
                OrganiserId = organiser.OrganiserId,
                EventName = "Race",
                Description = "Race description",
                EventDate = DateTime.UtcNow
            };
            context.Events.Add(eventItem);
            await context.SaveChangesAsync();

            EventService service = new EventService(context);
            Event? updated = await service.UpdateEventAsync(
                eventItem.EventId,
                eventItem,
                new List<int> { category.CategoryId });

            Assert.NotNull(updated);
            Assert.Contains(
                context.EventCategories,
                eventCategory => eventCategory.EventId == eventItem.EventId &&
                                 eventCategory.CategoryId == category.CategoryId);
        }

        [Fact]
        public async Task Event_Update_Cannot_Remove_Enrolled_Category()
        {
            string db = Guid.NewGuid().ToString();
            using RaceDayDbContext context = CreateContext(db);

            Organiser organiser = new Organiser
            {
                UserId = 1,
                FirstName = "A",
                Surname = "B",
                PhoneNumber = "1",
                CompanyName = "C",
                Email = "e@x.com"
            };
            Participant participant = new Participant
            {
                UserId = 2,
                FirstName = "P",
                Surname = "Q",
                PhoneNumber = "1",
                Email = "p@x.com",
                Gender = Gender.M
            };
            Category category = new Category { CategoryName = "Running", TransportType = TransportType.FootRace };
            context.Organisers.Add(organiser);
            context.Participants.Add(participant);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            Event eventItem = new Event
            {
                OrganiserId = organiser.OrganiserId,
                EventName = "Race",
                Description = "Race description",
                EventDate = DateTime.UtcNow
            };
            context.Events.Add(eventItem);
            await context.SaveChangesAsync();

            EventCategories eventCategory = new EventCategories
            {
                EventId = eventItem.EventId,
                CategoryId = category.CategoryId,
                DateOfCreation = DateTime.UtcNow
            };
            context.EventCategories.Add(eventCategory);
            await context.SaveChangesAsync();

            context.Enrollments.Add(new Enrollment
            {
                ParticipantId = participant.ParticipantId,
                EventCategoriesId = eventCategory.EventCategoriesId,
                EnrollmentDate = DateTime.UtcNow
            });
            await context.SaveChangesAsync();

            EventService service = new EventService(context);
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateEventAsync(
                eventItem.EventId,
                eventItem,
                new List<int>()));
        }

        [Fact]
        // Verifies participant can create an enrollment and that it is saved to the database.
        // Uses real services and an in-memory DbContext for full-stack controller -> service -> Db interaction.
        public async Task Participant_Can_Create_Enrollment_And_Is_Persisted()
        {
            string db = Guid.NewGuid().ToString();
            using RaceDayDbContext context = CreateContext(db);

            // seed participant user and participant entity
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Users>();
            Users pUser = new Users { UserName = "px", Role = UserRole.Participant };
            pUser.PasswordHash = hasher.HashPassword(pUser, "p");
            context.Users.Add(pUser);
            await context.SaveChangesAsync();

            Participant participant = new Participant { UserId = pUser.UserId, FirstName = "P", Surname = "X", PhoneNumber = "1", Email = "p@x.com", Gender = Gender.M };
            context.Participants.Add(participant);
            await context.SaveChangesAsync();

            // seed category, organiser, event, eventcategories
            Organiser organiser = new Organiser { UserId = pUser.UserId + 1, FirstName = "O", Surname = "O", PhoneNumber = "1", CompanyName = "C", Email = "o@x.com" };
            context.Organisers.Add(organiser);
            await context.SaveChangesAsync();

            Category cat = new Category { CategoryName = "Open", TransportType = TransportType.FootRace };
            context.Categories.Add(cat);
            await context.SaveChangesAsync();

            Event ev = new Event { OrganiserId = organiser.OrganiserId, EventName = "E2", Description = "d", EventDate = DateTime.UtcNow };
            context.Events.Add(ev);
            await context.SaveChangesAsync();

            EventCategories ec = new EventCategories { EventId = ev.EventId, CategoryId = cat.CategoryId, DateOfCreation = DateTime.UtcNow };
            context.EventCategories.Add(ec);
            await context.SaveChangesAsync();

            // prepare controller
            var enrollmentService = new EnrollmentService(context);
            var participantService = new ParticipantService(context);
            var controller = new RaceDayDBAPI.Controllers.EnrollmentController(enrollmentService, participantService);

            // set HttpContext user to participant
            var identity = new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, pUser.UserId.ToString()), new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Participant") }, "test");
            controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = new System.Security.Claims.ClaimsPrincipal(identity) } };

            Enrollment enrollment = new Enrollment { ParticipantId = participant.ParticipantId, EventCategoriesId = ec.EventCategoriesId, EnrollmentDate = DateTime.UtcNow };
            IActionResult createResult = await controller.CreateEnrollment(enrollment);
            Assert.IsType<CreatedAtActionResult>(createResult);

            // verify persisted
            Enrollment? stored = await context.Enrollments.FirstOrDefaultAsync(e => e.ParticipantId == participant.ParticipantId && e.EventCategoriesId == ec.EventCategoriesId);
            Assert.NotNull(stored);
        }
    }
}
