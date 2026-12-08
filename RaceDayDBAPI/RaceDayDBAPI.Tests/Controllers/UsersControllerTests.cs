using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using RaceDayDBAPI.Controllers;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Tests.Controllers
{
    public class UsersControllerTests
    {
        [Fact]
        public async Task GetUserById_AllowsOwner()
        {
            // Arrange
            Mock<IUserService> userServiceMock = new Mock<IUserService>();
            Users user = new Users { UserId = 42, UserName = "tester", Role = UserRole.Participant };
            userServiceMock.Setup(s => s.GetUserByIdAsync(42)).ReturnsAsync(user);

            UsersController controller = new UsersController(userServiceMock.Object);

            List<Claim> claims = new List<Claim>
            { 
                new Claim(ClaimTypes.NameIdentifier, "42")
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "CookieAuth");
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };

            // Act
            IActionResult actionResult = await controller.GetUserById(42);

            // Assert
            Assert.IsType<OkObjectResult>(actionResult);
        }

        [Fact]
        public async Task GetUserById_ForbidsWhenNotOwnerAndNotAdmin()
        {
            // Arrange
            Mock<IUserService> userServiceMock = new Mock<IUserService>();
            Users user = new Users { UserId = 99, UserName = "other", Role = UserRole.Participant };
            userServiceMock.Setup(s => s.GetUserByIdAsync(99)).ReturnsAsync(user);

            UsersController controller = new UsersController(userServiceMock.Object);

            ClaimsIdentity identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "42") }, "CookieAuth");
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };

            // Act
            IActionResult actionResult = await controller.GetUserById(99);

            // Assert - ForbidResult produced by controller when IsAdminOrOwner fails
            Assert.IsType<ForbidResult>(actionResult);
        }
    }
}
