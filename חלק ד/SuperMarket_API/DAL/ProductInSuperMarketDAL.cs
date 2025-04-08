using DBEntity.Models;
using IDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ProductInSuperMarketDAL : IProductInSuperMarketDAL
    {
        public async Task<ProductInSuperMarket> AddProductToSuperMarket(ProductInSuperMarket productInSuperMarket)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (productInSuperMarket != null)
                {
                    var product = await context.ProductInSuperMarkets.AddAsync(productInSuperMarket);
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
