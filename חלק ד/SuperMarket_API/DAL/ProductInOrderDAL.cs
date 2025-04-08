using DBEntity.Models;
using IDAL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ProductInOrderDAL: IProductInOrderDAL
    {
        public async Task<ProductInOrder> AddProductInOrder(ProductInOrder productInOrder)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (productInOrder != null)
                {
                    var product = await context.ProductInOrders.AddAsync(productInOrder);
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

        public async Task<List<ProductInOrder>> GetAllProductInOrder(int id)
        {

            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();

                if (int.IsNegative(id))
                    return await context.ProductInOrders.Select(o => (ProductInOrder)o).ToListAsync();

                else
                    return await context.ProductInOrders.Where(a => a.OrderId == id).Include(p=>p.Product).ToListAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}