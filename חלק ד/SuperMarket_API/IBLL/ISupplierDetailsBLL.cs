using DBEntity.Models;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface ISupplierDetailsBLL
    {
        Task<SupplierDetailsDTO> GetSupplierDetailsByNameAndPhone(string companyName, string phoneNumber);
        
        Task<List<SupplierDetailsDTO>> GetAllSupplierDetails();

        Task<SupplierDetailsDTO> AddSupplier(SupplierDetailsDTO supplierDetails);

    }
}
