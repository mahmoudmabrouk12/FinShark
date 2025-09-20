using Stock_Market.Models.User;

namespace Stock_Market.InterFaces
{
    public interface ITokenService
    {
        public  string CreateToken(AppUser user);
    }
}
