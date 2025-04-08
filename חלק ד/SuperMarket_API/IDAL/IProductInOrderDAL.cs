using DBEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IProductInOrderDAL
    {
        public Task<List<ProductInOrder>> GetAllProductInOrder(int id);

        Task<ProductInOrder> AddProductInOrder(ProductInOrder productInOrder);

    }
}
