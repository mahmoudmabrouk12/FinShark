using Stock_Market.DTOs.Comment;


namespace Stock_Market.DTOs.Stock
{
    public record StockDTO  
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;

        public decimal Purchase { get; set; }

        public decimal LastDiv { get; set; }

        public string Industry { get; set; } = string.Empty;
        public long MarkCap { get; set; }
        public List<CommentDTO> comments { get; set; } 


    }
}
