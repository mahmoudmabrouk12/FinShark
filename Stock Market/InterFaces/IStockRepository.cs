using Stock_Market.DTOs.Stock;
using Stock_Market.DTOs.StockDTOs;
using Stock_Market.Helpers;
using Stock_Market.Models;

namespace Stock_Market.InterFaces
{
    public interface IStockRepository
    {
        public Task<IReadOnlyList<StockDTO>> GetallAsync(QueryObject queryObject);
        public Task<StockDTO?> GetByIdAsync( int Id);
        public Task<StockDTO> CreateAsync( CreateDTO CreateDTO);
        public Task<StockDTO> UpdateAsync( UpdateDTO updateDTO);
        public Task<bool> DeleteAsync( int Id);
        Task<Stock?> GetBySymbolAsync(string symbol);
        Task<bool> StockExists(int id);
        

    }
}
