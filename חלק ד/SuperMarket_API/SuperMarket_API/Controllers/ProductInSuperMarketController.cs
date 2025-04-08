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

    public class ProductInSuperMarketController : Controller
    {

        private readonly IProductInSuperMarketBLL _productInSuperMarketBLL;

        public ProductInSuperMarketController(IProductInSuperMarketBLL productInSuperMarketBLL)
        {
            _productInSuperMarketBLL = productInSuperMarketBLL;
        }

        // GET: ProductInSuperMarketController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        // GET: ProductInSuperMarketController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        // GET: ProductInSuperMarketController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        // POST: ProductInSuperMarketController/Create
        [HttpPost]
        public async Task<ProductInSuperMarketDTO> AddProductToSuperMarket([FromBody] ProductInSuperMarketDTO productInSuperMarket)
        {
            try
            {
                return await _productInSuperMarketBLL.AddProductToSuperMarket(productInSuperMarket);
            }
            catch
            {
                return null;
            }
        }

        // GET: ProductInSuperMarketController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        // POST: ProductInSuperMarketController/Edit/5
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

        // GET: ProductInSuperMarketController/Delete/5
        //    public ActionResult Delete(int id)
        //    {
        //        return View();
        //    }

        //    // POST: ProductInSuperMarketController/Delete/5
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
