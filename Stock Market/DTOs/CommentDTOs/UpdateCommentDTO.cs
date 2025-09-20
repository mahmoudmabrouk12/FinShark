using System.ComponentModel.DataAnnotations;

namespace Stock_Market.DTOs.CommentDTOs
{
    
   public record UpdateCommentDTO
    {
        [Required(ErrorMessage = "Id is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(100, ErrorMessage = "Title can't exceed 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required")]
        [MaxLength(500, ErrorMessage = "Content can't exceed 500 characters")]
        public string Content { get; set; } = string.Empty;
    }

}
