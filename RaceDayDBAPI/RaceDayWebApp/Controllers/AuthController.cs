using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using RaceDayWebApp.Models;
using System.Security.Claims;

namespace RaceDayWebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _client;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("RaceDayDBAPI");

        }
        [HttpGet("")]
        [HttpGet("Login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO log)
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("auth/login", log);

            if (response.IsSuccessStatusCode)
            {
                UserDTO? user = await response.Content.ReadFromJsonAsync<UserDTO>();

                List<Claim> listOfClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Role, user.role)
                };

                ClaimsIdentity firstIdentity = new ClaimsIdentity(listOfClaims, "SharedCookie");
                ClaimsPrincipal firstPrincipal = new ClaimsPrincipal(firstIdentity);
                await HttpContext.SignInAsync("SharedCookie", firstPrincipal);

                if((user.role == "Organiser")  ||  (user.role == "Admin"))
                {
                    return RedirectToAction("Profile", "Organiser");
                }
                if(user.role == "Participant")
                {
                    return RedirectToAction("Profile", "Participant");
                }
                
            }
            ViewBag.ErrorMessage = "Login Failed.";

            return View(log);
        }

        [HttpGet("Register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO person)
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync("auth/Register", person);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Login", "Auth");
            }
            ViewBag.ErrorMessage = "Could not register User";
            return View(person);
        }

        [HttpGet("denied")]
        public IActionResult Denied()
        {
            return View();
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("SharedCookie");
            return RedirectToAction("Login", "Auth");
        }
    }
}
