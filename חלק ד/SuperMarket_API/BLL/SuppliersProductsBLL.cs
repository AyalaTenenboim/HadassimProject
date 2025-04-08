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
    public class SuppliersProductsBLL : ISuppliersProductsBLL
    {
        private readonly ILogger<SuppliersProductsBLL> _logger;
        private readonly ISuppliersProductsDAL _suppliersProductsDAL;
        AutoMapper.MapperConfiguration configSuppliersProductsConverter;

        public SuppliersProductsBLL(ISuppliersProductsDAL suppliersProductsDAL, ILogger<SuppliersProductsBLL> logger)
        {
            _logger = logger;
            _suppliersProductsDAL = suppliersProductsDAL;
            configSuppliersProductsConverter = new AutoMapper.MapperConfiguration(a =>
            {
                a.CreateMap<SuppliersProducts, SuppliersProductsDTO>()
                .ForMember(p => p.ProductId, o => o.MapFrom(d => d.ProductId))
                .ForMember(p => p.SupplierId, o => o.MapFrom(d => d.SupplierId))
                .ReverseMap();
                //.ForMember(p => p.ProductId, o => o.MapFrom(d => new List<ProductDetails> { d.Product })).ReverseMap();
                //a.CreateMap<ProductDetails, ProductDetailsDTO>();
            });
        }

        public async Task<SuppliersProductsDTO> AddSuppliersProducts(SuppliersProductsDTO suppliersProducts)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddSuppliersProducts)}");

            SuppliersProducts suppPro = convertSuppliersProducts(suppliersProducts);

            var suppProduct = await _suppliersProductsDAL.AddSuppliersProducts(suppPro);

            SuppliersProductsDTO suppliersProductsDTO = new SuppliersProductsDTO();
            suppliersProductsDTO = convertSuppliersProducts(suppProduct);

            return suppliersProductsDTO;
        }

        public async Task<List<SuppliersProductsDTO>> GetSupplierProductsById(int supplierId)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddSuppliersProducts)}");

            var suppProduct = await _suppliersProductsDAL.GetSupplierProductsById(supplierId);

            List<SuppliersProductsDTO> suppliersProductsDTO = new List<SuppliersProductsDTO>();

            suppProduct.ForEach(c => suppliersProductsDTO.Add(convertSuppliersProducts(c)));

            return suppliersProductsDTO;
        }

        private SuppliersProductsDTO convertSuppliersProducts(SuppliersProducts source)
        {
            AutoMapper.Mapper mapper = new(configSuppliersProductsConverter);

            SuppliersProductsDTO suppliersProducts = mapper.Map<SuppliersProductsDTO>(source);

            return suppliersProducts;

        }

        private SuppliersProducts convertSuppliersProducts(SuppliersProductsDTO source)
        {
            AutoMapper.Mapper mapper = new(configSuppliersProductsConverter);

            SuppliersProducts suppliersProducts = mapper.Map<SuppliersProducts>(source);

            return suppliersProducts;

        }
    }
}
