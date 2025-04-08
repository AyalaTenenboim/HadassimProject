using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IProductInOrderBLL
    {
        Task<List<ProductInOrderDTO>> GetAllProductInOrder(int id);

        Task<ProductInOrderDTO> AddProductInOrder(ProductInOrderDTO productInOrder);

    }
}
