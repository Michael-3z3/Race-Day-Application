using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace RaceDayDBAPI.Helpers
{
    public static class AuthExtensions
    {
        // Returns the current user's id from the NameIdentifier claim, or null if missing/invalid
        public static int? GetCurrentUserId(this ControllerBase controller)
        {
            string? idClaim = controller.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out int id)) return id;
            return null;
        }

        // Returns true when the current user is in role Admin
        public static bool IsAdmin(this ControllerBase controller)
        {
            return controller.User?.IsInRole("Admin") == true;
        }

        // Returns true when current user is Admin or their user id equals ownerUserId
        public static bool IsAdminOrOwner(this ControllerBase controller, int ownerUserId)
        {
            if (controller.IsAdmin()) return true;
            var current = controller.GetCurrentUserId();
            if (current == null) return false;
            return current.Value == ownerUserId;
        }
    }
}
