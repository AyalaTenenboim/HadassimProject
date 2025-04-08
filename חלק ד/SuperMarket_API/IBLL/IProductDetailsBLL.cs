using DBEntity.Models;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IProductDetailsBLL
    {
        Task<List<ProductDetailsDTO>> GetAllProductDetails();
        Task<List<ProductDetailsDTO>> GetProductDetails(int id);


        Task<ProductDetailsDTO> AddProduct(int supplierId, ProductDetailsDTO productDetails);

    }
}
