using DBEntity.Models;
using DTO;
using IBLL;
using IDAL;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class OrderBLL : IOrderBLL
    {
        private readonly ILogger<OrderBLL> _logger;
        private readonly IOrderDAL _orderDAL;
        AutoMapper.MapperConfiguration configOrderConverter;

        public OrderBLL(IOrderDAL OrderDAL, ILogger<OrderBLL> logger)
        {
            _logger = logger;
            _orderDAL = OrderDAL;
            configOrderConverter = new AutoMapper.MapperConfiguration(a =>
                     a.CreateMap<Orders, OrdersDTO>()
                     .ForMember(x => x.OrderId, s => s.MapFrom(p => p.OrderId))
                     .ReverseMap()
                     );
        }

        public async Task<List<OrdersDTO>> GetOrdersBySupplierId(int id)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetOrdersBySupplierId)}");

            var order = await _orderDAL.GetOrdersBySupplierId(id);

            List<OrdersDTO> orders = new List<OrdersDTO>();

            if (order != null)
            {
                order.ForEach(c => orders.Add(convertOrder(c)));
            }
            return orders;
        }
        public async Task<List<OrdersDTO>> GetAllOrders()
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetAllOrders)}");

            var order = await _orderDAL.GetAllOrders();

            List<OrdersDTO> orders = new List<OrdersDTO>();

            if (order != null)
            {
                order.ForEach(c => orders.Add(convertOrder(c)));
            }
            return orders;
        }

        public async Task<OrdersDTO> AddOrder(OrdersDTO order)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddOrder)}");

            Orders _order = convertOrder(order);

            var orders = await _orderDAL.AddOrder(_order);

            OrdersDTO orderDTO = new OrdersDTO();
            orderDTO = convertOrder(orders);

            return orderDTO;
        }
        public bool PutStatusOrder(int orderId, string newStatus)
        {
            try
            {
                return _orderDAL.PutStatusOrder(orderId, newStatus);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<OrdersDTO>> GetActiveOrders()
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetActiveOrders)}");

            var order = await _orderDAL.GetActiveOrders();

            List<OrdersDTO> orders = new List<OrdersDTO>();

            if (order != null)
            {
                order.ForEach(c => orders.Add(convertOrder(c)));
            }
            return orders;
        }

        private OrdersDTO convertOrder(Orders source)
        {
            AutoMapper.Mapper mapper = new(configOrderConverter);

            OrdersDTO order = mapper.Map<OrdersDTO>(source);

            return order;

        }

        private Orders convertOrder(OrdersDTO source)
        {
            AutoMapper.Mapper mapper = new(configOrderConverter);

            Orders order = mapper.Map<Orders>(source);

            return order;

        }
    }
}
