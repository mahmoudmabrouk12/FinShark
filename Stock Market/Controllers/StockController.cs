using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stock_Market.DTOs.Stock;
using Stock_Market.Helpers;
using Stock_Market.InterFaces;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly IStockRepository _stockRepository;

    public StockController(IStockRepository stockRepository)
    {
        _stockRepository = stockRepository;
    }

    [HttpGet("Get-All")]
    public async Task<IActionResult> GetAll([FromQuery] QueryObject queryObject) =>
        Ok(await _stockRepository.GetallAsync(queryObject));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _stockRepository.GetByIdAsync(id);
        return result is null ? NotFound("Stock not found") : Ok(result);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateDTO dto)
    {
        var result = await _stockRepository.CreateAsync(dto);
        return result is null ? BadRequest("Invalid stock data") : Ok(result);
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdateDTO dto)
    {
        var result = await _stockRepository.UpdateAsync(dto);
        return result is null ? NotFound("Stock not found or invalid data") : Ok(result);
    }

    [HttpDelete("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool success = await _stockRepository.DeleteAsync(id);
        return !success ? NotFound("Stock not found") : Ok("Deleted successfully");
    }
}
