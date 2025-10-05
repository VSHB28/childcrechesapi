using System.Security.Claims;

namespace ChildCreches.Utils
{
       public static class JwtHelperExtensions
    {
        public static int? GetUserId(this ClaimsPrincipal user)
        {
            var claimValue = user.FindFirst("UserId")?.Value;
            return int.TryParse(claimValue, out int userId) ? userId : null;
        }
        public static int? GetRoleId(this ClaimsPrincipal user)
        {
            var claimValue = user.FindFirst("RoleId")?.Value;
            return int.TryParse(claimValue, out int roleId) ? roleId : null;
        }

        
        public static int? GetPatnerId(this ClaimsPrincipal user)
        {
            var claimValue = user.FindFirst("PatnerId")?.Value;
            return int.TryParse(claimValue, out int patnerId) ? patnerId : null;
        }

       
        public static string? GetUserName(this ClaimsPrincipal user)
        {
            return user.FindFirst("UserName")?.Value;
        }
        public static string? GetEmail(this ClaimsPrincipal user)
        {
            return user.FindFirst("Email")?.Value;
        }
    }
}
