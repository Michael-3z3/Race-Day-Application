using System.Net.Http.Json;
using System.Linq;
using System.Net.Http;

namespace RaceDayDBAPI.Tests.Integration
{
    internal static class AuthHelper
    {
        public static async Task<string> LoginAndGetCookieAsync(HttpClient client, string username, string password)
        {
            var login = new { Username = username, Password = password };
            HttpResponseMessage resp = await client.PostAsJsonAsync("/auth/login", login);
            resp.EnsureSuccessStatusCode();

            if (!resp.Headers.TryGetValues("Set-Cookie", out var cookies))
            {
                throw new InvalidOperationException("Login did not return Set-Cookie header.");
            }
            string setCookie = cookies.First();
            string cookiePair = setCookie.Split(';')[0];
            return cookiePair;
        }
    }
}
