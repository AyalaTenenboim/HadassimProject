using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IProductInSuperMarketBLL
    {
        Task<ProductInSuperMarketDTO> AddProductToSuperMarket(ProductInSuperMarketDTO productInSuperMarket);
    }
}
