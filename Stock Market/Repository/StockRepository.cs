using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Stock_Market.Data;
using Stock_Market.DTOs.Stock;
using Stock_Market.Helpers;
using Stock_Market.InterFaces;
using Stock_Market.Models;

namespace Stock_Market.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public StockRepository(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StockDTO> CreateAsync(CreateDTO createDTO)
        {
            if (createDTO is null || string.IsNullOrWhiteSpace(createDTO.CompanyName) || createDTO.Purchase <= 0)
                return null;

            var stock = _mapper.Map<Stock>(createDTO);
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();

            return _mapper.Map<StockDTO>(stock);


        }


        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0) return false;

            var stock = await _context.Stocks.FindAsync(id);
            if (stock is null) return false;

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
            return true;

        }


        public async Task<IReadOnlyList<StockDTO>> GetallAsync(QueryObject queryObject)
        {
            var stocksQuery = _context.Stocks
                .Include(l => l.comments)
                .AsNoTracking()
                .AsQueryable();

            // Filtering
            if (!string.IsNullOrWhiteSpace(queryObject.Symbol))
            {
                stocksQuery = stocksQuery.Where(l => l.Symbol == queryObject.Symbol);
            }

            if (!string.IsNullOrWhiteSpace(queryObject.CompanyName))
            {
                stocksQuery = stocksQuery.Where(l => l.CompanyName == queryObject.CompanyName);
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(queryObject.SortBy))
            {
                if (queryObject.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
                {
                    stocksQuery = queryObject.IsDecsinding
                        ? stocksQuery.OrderByDescending(s => s.Symbol)
                        : stocksQuery.OrderBy(s => s.Symbol);
                }
                else if (queryObject.SortBy.Equals("CompanyName", StringComparison.OrdinalIgnoreCase))
                {
                    stocksQuery = queryObject.IsDecsinding
                        ? stocksQuery.OrderByDescending(s => s.CompanyName)
                        : stocksQuery.OrderBy(s => s.CompanyName);
                }
            }

            // Pagination
            var skipNumber = (queryObject.PageNumber - 1) * queryObject.PageSize;
            stocksQuery = stocksQuery.Skip(skipNumber).Take(queryObject.PageSize);

            // Execute Query
            var stocks = await stocksQuery.ToListAsync();

            return _mapper.Map<IReadOnlyList<StockDTO>>(stocks);
        }



        public async Task<StockDTO?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            var stock = await _context.Stocks.Include(l => l.comments).AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            return stock is null ? null : _mapper.Map<StockDTO>(stock);
        }

        public async Task<StockDTO> UpdateAsync(UpdateDTO updateDTO)
        {
            if (updateDTO is null || updateDTO.Id <= 0 || string.IsNullOrWhiteSpace(updateDTO.CompanyName) || updateDTO.Purchase <= 0)
                return null;

            var stock = await _context.Stocks.FindAsync(updateDTO.Id);
            if (stock is null) return null;

            _mapper.Map(updateDTO, stock);
            _context.Stocks.Update(stock);
            await _context.SaveChangesAsync();

            return _mapper.Map<StockDTO>(stock);
        }
        public async Task<Stock?> GetBySymbolAsync(string symbol)
        {
            return await _context.Stocks.FirstOrDefaultAsync(s => s.Symbol == symbol);
        }

        public Task<bool> StockExists(int id)
        {
            return _context.Stocks.AnyAsync(s => s.Id == id);
        }


    }
}
