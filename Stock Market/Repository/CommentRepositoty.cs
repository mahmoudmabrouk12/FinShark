
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Stock_Market.Data;
using Stock_Market.DTOs.Comment;
using Stock_Market.DTOs.CommentDTOs;
using Stock_Market.InterFaces;
using Stock_Market.Models;

namespace Stock_Market.Repository
{
    public class CommentRepositoty : ICommentRepositoty
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CommentRepositoty(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommentDTO> CreateAsync(CommentCreateDTO commentCreateDTO)
        {
            var stock = 
                await _context.Stocks.FirstOrDefaultAsync(l => l.Id == commentCreateDTO.StockId);
            if (stock == null) 
                throw new Exception("Stock Is Not Found");

            var result = _mapper.Map<Comment>(commentCreateDTO);

            await _context.AddAsync(result);
            await _context.SaveChangesAsync();


            return _mapper.Map<CommentDTO>(result);

        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var comment = await _context.Comments.FindAsync(id);
            if (comment is null) return false;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IReadOnlyList<CommentDTO>> GetallAsync()
        {
            var Comments = await _context.Comments.AsNoTracking().ToListAsync();
            return !Comments.Any()
                ? new List<CommentDTO>()
                : _mapper.Map<IReadOnlyList<CommentDTO>>(Comments);
        }

        public async Task<CommentDTO?> GetByIdAsync(int Id)
        {
            if (Id <= 0) return null;

            var comment = await _context.Comments.AsNoTracking().FirstOrDefaultAsync(s => s.Id == Id);
            return comment is null ? null : _mapper.Map<CommentDTO>(comment);
        }

        public async Task<CommentDTO> UpdateAsync(UpdateCommentDTO updateCommentDTO)
        {
            var comment =
                await _context.Comments.FirstOrDefaultAsync(l => l.Id == updateCommentDTO.Id);
            if(comment is null)
                 throw new Exception("Comment not found");

            _mapper.Map(updateCommentDTO, comment);

            await _context.SaveChangesAsync();

            return _mapper.Map<CommentDTO>(comment);
        }
    }
}
