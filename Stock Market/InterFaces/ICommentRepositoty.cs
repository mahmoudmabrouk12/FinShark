using Stock_Market.DTOs.Comment;
using Stock_Market.DTOs.CommentDTOs;

namespace Stock_Market.InterFaces
{
    public interface ICommentRepositoty
    {

        public Task<IReadOnlyList<CommentDTO>> GetallAsync();
        public Task<CommentDTO?> GetByIdAsync(int Id);
        public Task<CommentDTO> CreateAsync(CommentCreateDTO commentCreateDTO);
        public Task<CommentDTO> UpdateAsync(UpdateCommentDTO updateCommentDTO);

        public Task<bool> DeleteAsync(int Id);

    }
}
