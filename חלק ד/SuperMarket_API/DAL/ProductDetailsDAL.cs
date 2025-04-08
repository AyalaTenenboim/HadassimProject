using DBEntity.Models;
using IDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ProductDetailsDAL : IProductDetailsDAL
    {
        public async Task<List<ProductDetails>> GetAllProductDetails()
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();

                return context.ProductDetails.ToList();

            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<List<ProductDetails>> GetProductDetails(int id)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();

                if (int.IsNegative(id))
                    return context.ProductDetails.Select(o => (ProductDetails)o).ToList();

                else
                    return context.ProductDetails.Where(a => a.ProductId.Equals(id)).Select(c => (ProductDetails)c).ToList();

            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<ProductDetails> AddProduct(int supplierId, ProductDetails productDetails)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (productDetails != null)
                {
                    var product = await context.ProductDetails.AddAsync(productDetails);
                    await context.SaveChangesAsync();
                    return product.Entity;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
