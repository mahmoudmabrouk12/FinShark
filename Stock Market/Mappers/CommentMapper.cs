using AutoMapper;
using Stock_Market.DTOs.Comment;
using Stock_Market.DTOs.CommentDTOs;
using Stock_Market.Models;

namespace Stock_Market.Mappers
{
    public class CommentMapper : Profile
    {
        public CommentMapper() 
        {
            CreateMap<CommentDTO, Comment>().ReverseMap();
            CreateMap<CommentCreateDTO, Comment>().ReverseMap();
            CreateMap<UpdateCommentDTO, Comment>().ReverseMap();

        }
    }
}
