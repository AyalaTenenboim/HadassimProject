using DBEntity.Models;
using IDAL;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class OrderDAL : IOrderDAL
    {
        public async Task<List<Orders>> GetOrdersBySupplierId(int id)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();

                if (int.IsNegative(id))
                    return context.Orders.Select(o => (Orders)o).ToList();

                else
                    return context.Orders.Where(a => a.SupplierId.Equals(id)).Select(c => (Orders)c).ToList();

            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<List<Orders>> GetAllOrders()
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                return context.Orders.Select(o => (Orders)o).ToList();
            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<Orders> AddOrder(Orders _order)
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();
                if (_order != null)
                {
                    var order = await context.Orders.AddAsync(_order);
                    await context.SaveChangesAsync();
                    return order.Entity;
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

        public bool PutStatusOrder(int orderId, string newStatus)
        {
            try
            {
                using (var context = new DbsuperMarketContext())
                {
                    var order = context.Orders.FirstOrDefault(o => o.OrderId == orderId);
                    if (order != null)
                    {
                        order.StatusOrder = newStatus;
                        context.SaveChanges();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<Orders>> GetActiveOrders()
        {
            try
            {
                using DbsuperMarketContext context = new DbsuperMarketContext();

                return context.Orders.Where(a => ((a.StatusOrder == "בהמתנה") || (a.StatusOrder == "בתהליך"))).Select(c => (Orders)c).ToList();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
