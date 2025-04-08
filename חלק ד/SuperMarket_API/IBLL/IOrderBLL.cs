using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IOrderBLL
    {
        Task<List<OrdersDTO>> GetOrdersBySupplierId(int id);

        Task<List<OrdersDTO>> GetAllOrders();

        Task<List<OrdersDTO>> GetActiveOrders();

        Task<OrdersDTO> AddOrder(OrdersDTO order);

        bool PutStatusOrder(int orderId, string newStatus);

    }
}
