using BLL;
using DTO;
using IBLL;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SuperMarket_API.Controllers
{
    [EnableCors("_myAllowSpecificOrigins")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {


        private readonly IOrderBLL _orderBLL;

        public OrderController(IOrderBLL orderBLL)
        {
            _orderBLL = orderBLL;
        }

        // GET: OrderController
        [HttpGet("{id}")]
        public async Task<List<OrdersDTO>> GetOrdersBySupplierId(int id)
        {
            return await _orderBLL.GetOrdersBySupplierId(id);
        }


        // GET: OrderController

        [HttpGet()]
        public async Task<List<OrdersDTO>> GetAllOrders()
        {
            return await _orderBLL.GetAllOrders();
        }


        [HttpGet("ActiveOrders")]
        public async Task<List<OrdersDTO>> GetActiveOrders()
        {
            return await _orderBLL.GetActiveOrders();
        }

        //    public ActionResult Index()
        //    {
        //        return View();
        //    }

        //    // GET: OrderController/Details/5
        //    public ActionResult Details(int id)
        //    {
        //        return View();
        //    }
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<OrdersDTO> AddOrder([FromBody] OrdersDTO order)
        {
            try
            {
                return await _orderBLL.AddOrder(order);
            }
            catch
            {
                return null;
            }
        }

        [HttpPut("{orderId}/{newStatus}")]
        public bool PutStatusOrder(int orderId, string newStatus)
        {
            return _orderBLL.PutStatusOrder(orderId, newStatus);
        }

        //    // GET: OrderController/Create
        //    public ActionResult Create()
        //    {
        //        return View();
        //    }

        //    // POST: OrderController/Create
        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public ActionResult Create(IFormCollection collection)
        //    {
        //        try
        //        {
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch
        //        {
        //            return View();
        //        }
        //    }

        //    // GET: OrderController/Edit/5
        //    public ActionResult Edit(int id)
        //    {
        //        return View();
        //    }

        //    // POST: OrderController/Edit/5
        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public ActionResult Edit(int id, IFormCollection collection)
        //    {
        //        try
        //        {
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch
        //        {
        //            return View();
        //        }
        //    }

        //    // GET: OrderController/Delete/5
        //    public ActionResult Delete(int id)
        //    {
        //        return View();
        //    }

        //    // POST: OrderController/Delete/5
        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public ActionResult Delete(int id, IFormCollection collection)
        //    {
        //        try
        //        {
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch
        //        {
        //            return View();
        //        }
        //    }
    }
}
