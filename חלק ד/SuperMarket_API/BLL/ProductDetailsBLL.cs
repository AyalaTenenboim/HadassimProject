using DBEntity.Models;
using DTO;
using IBLL;
using IDAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DAL;

namespace BLL
{
    public class ProductDetailsBLL : IProductDetailsBLL
    {
        private readonly ILogger<ProductDetailsBLL> _logger;
        private readonly IProductDetailsDAL _productDetailsDAL;
        private readonly ISuppliersProductsBLL _suppliersProductsBLL;
        AutoMapper.MapperConfiguration configProductConverter;

        public ProductDetailsBLL(IProductDetailsDAL productDetailsDAL, ISuppliersProductsBLL suppliersProductsBLL, ILogger<ProductDetailsBLL> logger)
        {
            _logger = logger;
            _productDetailsDAL = productDetailsDAL;
            _suppliersProductsBLL = suppliersProductsBLL;
            configProductConverter = new AutoMapper.MapperConfiguration(a =>  
                     a.CreateMap<ProductDetails, ProductDetailsDTO>()
                     .ForMember(x => x.ProductId, s => s.MapFrom(p => p.ProductId))
                     .ReverseMap()
                     );
        }

        public async Task<List<ProductDetailsDTO>> GetAllProductDetails()
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetAllProductDetails)}");

            var product = await _productDetailsDAL.GetAllProductDetails();

            List<ProductDetailsDTO> productsDetails = new List<ProductDetailsDTO>();

            product.ForEach(c => productsDetails.Add(convertProduct(c)));

            return productsDetails;
        }
        public async Task<List<ProductDetailsDTO>> GetProductDetails(int id)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetProductDetails)}");

            var product = await _productDetailsDAL.GetProductDetails(id);

            List<ProductDetailsDTO> productsDetails = new List<ProductDetailsDTO>();

            product.ForEach(c => productsDetails.Add(convertProduct(c)));

            return productsDetails;
        }

        public async Task<ProductDetailsDTO> AddProduct(int supplierId, ProductDetailsDTO productDetails)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddProduct)}");

            ProductDetails productDetail = convertProduct(productDetails);

            var product = await _productDetailsDAL.AddProduct(supplierId, productDetail);

            if (product == null)
                return null;

            ProductDetailsDTO productDetailsDTO = new ProductDetailsDTO();
            productDetailsDTO = convertProduct(product);

            SuppliersProductsDTO suppliersProductsDTO = new SuppliersProductsDTO
            {
                SupplierId = supplierId,
                ProductId = product.ProductId
            };

            var supplierProductAdded = await _suppliersProductsBLL.AddSuppliersProducts(suppliersProductsDTO);

            return productDetailsDTO;
        }

        private ProductDetailsDTO convertProduct(ProductDetails source)
        {
            AutoMapper.Mapper mapper = new(configProductConverter);

            ProductDetailsDTO product = mapper.Map<ProductDetailsDTO>(source);

            return product;

        }

        private ProductDetails convertProduct(ProductDetailsDTO source)
        {
            AutoMapper.Mapper mapper = new(configProductConverter);

            ProductDetails product = mapper.Map<ProductDetails>(source);

            return product;

        }
    }
}
