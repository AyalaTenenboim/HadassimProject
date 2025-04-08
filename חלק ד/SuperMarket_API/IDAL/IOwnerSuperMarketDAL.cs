using DBEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IOwnerSuperMarketDAL
    {

        public Task<OwnerSuperMarket> GetOwnerSuperMarketByNameAndPhone(string ownerSuperMarketName, string ownerSuperMarketphone);
    }
}
