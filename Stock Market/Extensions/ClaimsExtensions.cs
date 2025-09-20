using System.Security.Claims;

namespace FinShark.api.Extensions
{
    public static class ClaimsExtensions
    {
        public static string GetUsername(this ClaimsPrincipal user)
        {
            return user.Claims.FirstOrDefault(predicate: c =>
                c.Type.Equals("https://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname"))?.Value;
        }
    }
}
