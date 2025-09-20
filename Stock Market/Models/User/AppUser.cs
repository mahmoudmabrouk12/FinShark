using Microsoft.AspNetCore.Identity;

namespace Stock_Market.Models.User
{
    public class AppUser : IdentityUser
    {
        public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
        public ICollection<Portfolio>  portfolios { get; set; } = new List<Portfolio>();



    }
}
