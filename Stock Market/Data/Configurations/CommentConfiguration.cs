using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stock_Market.Models;

namespace Stock_Market.Data.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.HasData(
    new Comment { Id = 1, StockId = 1, Title = "Great Stock", Content = "I think this stock will go up in value!", CreatedOn = new DateTime(2025, 09, 15) },
    new Comment { Id = 2, StockId = 2, Title = "Not Sure", Content = "I am not confident about this stock.", CreatedOn = new DateTime(2025, 09, 14) },
    new Comment { Id = 3, StockId = 1, Title = "Amazing", Content = "This stock has strong fundamentals.", CreatedOn = new DateTime(2025, 09, 13) },
    new Comment { Id = 4, StockId = 3, Title = "Overpriced", Content = "The stock price is too high compared to earnings.", CreatedOn = new DateTime(2025, 09, 12) }


        );
        }
    }
}
