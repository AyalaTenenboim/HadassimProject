using DBEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IOrderDAL
    {
        public Task<List<Orders>> GetOrdersBySupplierId(int id);

        public Task<List<Orders>> GetAllOrders();

        public Task<List<Orders>> GetActiveOrders();

        public Task<Orders> AddOrder(Orders order);

        bool PutStatusOrder(int orderId, string newStatus);
    }
}
