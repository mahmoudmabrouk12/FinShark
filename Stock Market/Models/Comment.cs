using Stock_Market.Models.User;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock_Market.Models
{
    [Table("Comments")]

    public class Comment : BaseEntity<int>
    {
        public int StockId { get; set; }
        public Stock? Stock { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }


    }
}
