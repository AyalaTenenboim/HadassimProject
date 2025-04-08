using DBEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface ISuppliersProductsDAL
    {
        public Task<SuppliersProducts> AddSuppliersProducts(SuppliersProducts suppliersProducts);
        public Task<List<SuppliersProducts>> GetSupplierProductsById(int supplierId);
    }
}
