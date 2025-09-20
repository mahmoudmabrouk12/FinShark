using Stock_Market.Models;

namespace Stock_Market.InterFaces
{
    public interface IFMPService
    {
        Task<Stock> FindStockBySymbolAsync(string symbol);
    }
}
