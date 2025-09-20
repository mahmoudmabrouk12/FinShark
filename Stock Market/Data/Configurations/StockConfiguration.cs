using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stock_Market.Models;

namespace Stock_Market.Data.Configurations
{
    public class StockConfiguration : IEntityTypeConfiguration<Stock>
    {
        public void Configure(EntityTypeBuilder<Stock> builder)
        {
            builder.HasMany(e => e.appUsers).WithMany(e => e.Stocks)
                .UsingEntity<Portfolio>();

            builder.HasData
                (new Stock { Id = 1, Symbol = "AAPL", CompanyName = "Apple Inc.", Purchase = 175.35m, LastDiv = 0.24m, Industry = "Technology", MarkCap = 2900000000000 },
             new Stock { Id = 2, Symbol = "MSFT", CompanyName = "Microsoft Corp.", Purchase = 330.12m, LastDiv = 0.56m, Industry = "Technology", MarkCap = 2500000000000 },
             new Stock { Id = 3, Symbol = "TSLA", CompanyName = "Tesla Inc.", Purchase = 250.50m, LastDiv = 0.00m, Industry = "Automotive", MarkCap = 800000000000 }

            );
        }
    }
}
