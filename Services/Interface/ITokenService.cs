using Microsoft.AspNetCore.Identity;

namespace jwt.Services.Interface
{
    public interface ITokenService
    {
        string CreateJWTTokenAsync(IdentityUser user, IList<string> roles);
    }
}