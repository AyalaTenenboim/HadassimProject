using DBEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IProductDetailsDAL
    {
        public Task<List<ProductDetails>> GetAllProductDetails();
        public Task<List<ProductDetails>> GetProductDetails(int id);
        public Task<ProductDetails> AddProduct(int supplierId, ProductDetails productDetails);
    }
}
