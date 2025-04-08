using DAL;
using DBEntity.Models;
using DTO;
using IBLL;
using IDAL;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ProductInSuperMarketBLL : IProductInSuperMarketBLL
    {
        private readonly ILogger<ProductInSuperMarketBLL> _logger;
        private readonly IProductInSuperMarketDAL _productInSuperMarketDAL;
        AutoMapper.MapperConfiguration configProductInSuperMarketConverter;

        public ProductInSuperMarketBLL(IProductInSuperMarketDAL productInSuperMarketDAL, ILogger<ProductInSuperMarketBLL> logger)
        {
            _logger = logger;
            _productInSuperMarketDAL = productInSuperMarketDAL;
            configProductInSuperMarketConverter = new AutoMapper.MapperConfiguration(a =>
                     a.CreateMap<ProductInSuperMarket, ProductInSuperMarketDTO>()
                     .ForMember(x => x.ProductInSuperMarketId, s => s.MapFrom(p => p.ProductInSuperMarketId))
                     .ReverseMap()
                     );
        }

        public async Task<ProductInSuperMarketDTO> AddProductToSuperMarket(ProductInSuperMarketDTO productInSuperMarket)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddProductToSuperMarket)}");

            ProductInSuperMarket product = convertProductInSuperMarket(productInSuperMarket);

            var addedProduct = await _productInSuperMarketDAL.AddProductToSuperMarket(product);

            ProductInSuperMarketDTO productInSuperMarketDTO = new ProductInSuperMarketDTO();
            productInSuperMarketDTO = convertProductInSuperMarket(addedProduct);

            return productInSuperMarketDTO;
        }

        private ProductInSuperMarketDTO convertProductInSuperMarket(ProductInSuperMarket source)
        {
            AutoMapper.Mapper mapper = new(configProductInSuperMarketConverter);

            ProductInSuperMarketDTO productInSuperMarket = mapper.Map<ProductInSuperMarketDTO>(source);

            return productInSuperMarket;

        }

        private ProductInSuperMarket convertProductInSuperMarket(ProductInSuperMarketDTO source)
        {
            AutoMapper.Mapper mapper = new(configProductInSuperMarketConverter);

            ProductInSuperMarket productInSuperMarket = mapper.Map<ProductInSuperMarket>(source);

            return productInSuperMarket;

        }

    }
}
