using DBEntity.Models;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface ISuppliersProductsBLL
    {
        Task<SuppliersProductsDTO> AddSuppliersProducts(SuppliersProductsDTO suppliersProducts);
        Task<List<SuppliersProductsDTO>> GetSupplierProductsById(int supplierId);
    }
}
