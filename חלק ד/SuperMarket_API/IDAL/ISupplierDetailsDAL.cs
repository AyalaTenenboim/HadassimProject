using DBEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface ISupplierDetailsDAL
    {

        public Task<SupplierDetails> GetSupplierDetailsByNameAndPhone(string companyName, string phoneNumber);
        public Task<List<SupplierDetails>> GetAllSupplierDetails();

        public Task<SupplierDetails> AddSupplier(SupplierDetails supplierDetails);
    }
}
