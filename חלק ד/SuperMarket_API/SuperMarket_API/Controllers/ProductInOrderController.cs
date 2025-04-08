using BLL;
using DBEntity.Models;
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

    public class ProductInOrderController : Controller
    {

        private readonly IProductInOrderBLL _productInOrderBLL;

        public ProductInOrderController(IProductInOrderBLL productInOrderBLL)
        {
            _productInOrderBLL = productInOrderBLL;
        }

        [HttpGet("{id}")]
        public async Task<List<ProductInOrderDTO>> GetAllProductInOrder(int id)
        {
            return await _productInOrderBLL.GetAllProductInOrder(id);
        }


        // GET: ProductInOrderController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        //// GET: ProductInOrderController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        //// GET: ProductInOrderController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        // POST: ProductInOrderController/Create
        [HttpPost]
        public async Task<ProductInOrderDTO> AddProductInOrder([FromBody] ProductInOrderDTO productInOrder)
        {
            try
            {
                return await _productInOrderBLL.AddProductInOrder(productInOrder);

            }
            catch
            {
                return null;
            }
        }

        //// GET: ProductInOrderController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: ProductInOrderController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: ProductInOrderController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: ProductInOrderController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}
