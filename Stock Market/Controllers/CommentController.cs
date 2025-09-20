using Microsoft.AspNetCore.Mvc;
using Stock_Market.DTOs.CommentDTOs;
using Stock_Market.InterFaces;

namespace Stock_Market.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepositoty commentRepositoty;

        public CommentController(ICommentRepositoty commentRepositoty)
        {
            this.commentRepositoty = commentRepositoty;
        }
        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAll() =>
        Ok(await commentRepositoty.GetallAsync());

        [HttpGet("Get-By-Id/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await commentRepositoty.GetByIdAsync(id);
            return result is null ? NotFound("Comment not found") : Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateComment([FromBody] CommentCreateDTO dto)
        {
            try
            {
                var comment = await commentRepositoty.CreateAsync(dto);
                return Ok(new { message = "Comment added successfully", data = comment });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateComment([FromBody] UpdateCommentDTO dto)
        {
            try
            {
                var updatedComment = await commentRepositoty.UpdateAsync(dto);
                return Ok(new { message = "Comment updated successfully", data = updatedComment });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool success = await commentRepositoty.DeleteAsync(id);
            return !success ? NotFound("Stock not found") : Ok("Deleted successfully");
        }


    }
}
