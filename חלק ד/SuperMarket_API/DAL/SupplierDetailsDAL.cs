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
    public class SupplierDetailsDAL : ISupplierDetailsDAL
    {
        public async Task<SupplierDetails> GetSupplierDetailsByNameAndPhone(string companyName, string phoneNumber)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (!string.IsNullOrEmpty(companyName) && !string.IsNullOrEmpty(phoneNumber))
                {
                    return context.SupplierDetails.Where(supplier => (supplier.CompanyName.Contains(companyName)) && (supplier.SupplierPhoneNumber.Contains(phoneNumber))).Select(a => (SupplierDetails)a).ToList()[0];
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

        public async Task<List<SupplierDetails>> GetAllSupplierDetails()
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();

                return context.SupplierDetails.ToList();

            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<SupplierDetails> AddSupplier(SupplierDetails supplierDetails)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (supplierDetails != null)
                {
                    var supplier = await context.SupplierDetails.AddAsync(supplierDetails);
                    await context.SaveChangesAsync();
                    return supplier.Entity;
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
