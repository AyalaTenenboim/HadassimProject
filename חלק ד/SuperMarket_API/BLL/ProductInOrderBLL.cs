using DAL;
using DBEntity.Models;
using DTO;
using IBLL;
using IDAL;
using Microsoft.Extensions.Logging;
using NHibernate.Criterion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ProductInOrderBLL : IProductInOrderBLL
    {
        private readonly ILogger<ProductInOrderBLL> _logger;
        private readonly IProductInOrderDAL _productInOrderDAL;
        AutoMapper.MapperConfiguration configProductInOrderConverter;

        public ProductInOrderBLL(IProductInOrderDAL productInOrderDAL, ILogger<ProductInOrderBLL> logger)
        {
            _logger = logger;
            _productInOrderDAL = productInOrderDAL;
            configProductInOrderConverter = new AutoMapper.MapperConfiguration(a =>
            {
                //a.CreateMap<ProductInOrder, ProductInOrderDTO>()
                //.ForMember(p => p.ProductId, o => o.MapFrom(d => new List<ProductDetails> { d.Product })).ReverseMap();
                //a.CreateMap<ProductDetails, ProductDetailsDTO>();

                a.CreateMap<ProductInOrder, ProductInOrderDTO>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.ProductId))
                .ReverseMap()
                .ForMember(dest => dest.Product, opt => opt.Ignore());
            });
        }

        public async Task<ProductInOrderDTO> AddProductInOrder(ProductInOrderDTO productInOrder)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddProductInOrder)}");

            ProductInOrder product = convertProduct(productInOrder);

            var addedProduct = await _productInOrderDAL.AddProductInOrder(product);

            ProductInOrderDTO productInOrderDTO = new ProductInOrderDTO();
            productInOrderDTO = convertProduct(addedProduct);

            return productInOrderDTO;
        }

        public async Task<List<ProductInOrderDTO>> GetAllProductInOrder(int id)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetAllProductInOrder)}");

            var product = await _productInOrderDAL.GetAllProductInOrder(id);

            List<ProductInOrderDTO> productInOrder = new List<ProductInOrderDTO>();

            product.ForEach(c => productInOrder.Add(convertProduct(c)));

            return productInOrder;
        }
        private ProductInOrderDTO convertProduct(ProductInOrder source)
        {
            AutoMapper.Mapper mapper = new(configProductInOrderConverter);

            ProductInOrderDTO product = mapper.Map<ProductInOrderDTO>(source);

            return product;

        }
        private ProductInOrder convertProduct(ProductInOrderDTO source)
        {
            AutoMapper.Mapper mapper = new(configProductInOrderConverter);

            ProductInOrder product = mapper.Map<ProductInOrder>(source);

            return product;

        }
    }
}
