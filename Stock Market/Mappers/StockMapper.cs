using AutoMapper;
using Stock_Market.DTOs.Stock;
using Stock_Market.DTOs.StockDTOs;
using Stock_Market.Models;

namespace Stock_Market.Mappers
{
    public class StockMapper : Profile
    {
        public StockMapper() 
        {

            CreateMap<Stock,StockDTO>().ReverseMap();

            CreateMap<Stock, CreateDTO>().ReverseMap();

            CreateMap<Stock, UpdateDTO>().ReverseMap();




        }
     
    }

}
