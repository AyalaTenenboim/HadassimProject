using DBEntity.Models;
using IDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class OwnerSuperMarketDAL : IOwnerSuperMarketDAL
    {
        public async Task<OwnerSuperMarket> GetOwnerSuperMarketByNameAndPhone(string ownerSuperMarketName, string ownerSuperMarketphone)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (!string.IsNullOrEmpty(ownerSuperMarketName) && !string.IsNullOrEmpty(ownerSuperMarketphone))
                {
                    return context.OwnerSuperMarkets.Where(owner => (owner.OwnerSuperMarketName.Contains(ownerSuperMarketName)) && (owner.OwnerSuperMarketPhone.Contains(ownerSuperMarketphone))).Select(a => (OwnerSuperMarket)a).ToList()[0];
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
