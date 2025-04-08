using DBEntity.Models;
using DTO;
using IDAL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SuppliersProductsDAL : ISuppliersProductsDAL
    {
        public async Task<SuppliersProducts> AddSuppliersProducts(SuppliersProducts suppliersProducts)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (suppliersProducts != null)
                {
                    var supplierProduct = await context.SuppliersProducts.AddAsync(suppliersProducts);
                    await context.SaveChangesAsync();
                    return supplierProduct.Entity;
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

        public async Task<List<SuppliersProducts>> GetSupplierProductsById(int supplierId)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                var supplierProducts = await context.SuppliersProducts.Where(s => s.SupplierId == supplierId).Include(p => p.Product).ToListAsync();
                return supplierProducts;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
