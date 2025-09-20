using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Stock_Market.DTOs.Stock
{
    public record UpdateDTO
    {
      
    
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
        [DefaultValue(1)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Symbol is required")]
        [MaxLength(10, ErrorMessage = "Symbol can't exceed 10 characters")]
        public string Symbol { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company Name is required")]
        [MaxLength(100, ErrorMessage = "Company Name can't exceed 100 characters")]
        public string CompanyName { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Purchase price must be greater than 0")]
        public decimal Purchase { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Last Dividend must be 0 or greater")]
        public decimal LastDiv { get; set; }

        [Required(ErrorMessage = "Industry is required")]
        [MaxLength(50, ErrorMessage = "Industry can't exceed 50 characters")]
        public string Industry { get; set; } = string.Empty;

        [Range(1, long.MaxValue, ErrorMessage = "Market Cap must be greater than 0")]
        public long MarkCap { get; set; }
    }

}

