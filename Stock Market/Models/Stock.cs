using Stock_Market.Models.User;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock_Market.Models
{
    [Table("Socks")]
    public class Stock : BaseEntity<int>
    {
      
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty ;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Purchase { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LastDiv { get; set; }

        public string Industry { get; set; } = string.Empty;
        public long MarkCap { get; set; } 

        public List<Comment> comments { get; set; } = new List<Comment>();
        public ICollection<AppUser> appUsers { get; set; } = new List<AppUser>();
        public ICollection<Portfolio> portfolios { get; set; } = new List<Portfolio>();




    }
}
