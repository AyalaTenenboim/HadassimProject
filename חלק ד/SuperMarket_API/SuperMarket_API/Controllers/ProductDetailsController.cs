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
    public class ProductDetailsController : Controller
    {
        // GET: ProductDetailsController

        private readonly IProductDetailsBLL _productDetailsBLL;

        public ProductDetailsController(IProductDetailsBLL productDetailsBLL)
        {
            _productDetailsBLL = productDetailsBLL;
        }

        // GET: ProductDetailsController
        [HttpGet]
        public async Task<List<ProductDetailsDTO>> GetAllProductDetails()
        {
            return await _productDetailsBLL.GetAllProductDetails();
        }
        [HttpGet("{id}")]
        public async Task<List<ProductDetailsDTO>> GetProductDetails(int id)
        {
            return await _productDetailsBLL.GetProductDetails(id);
        }

        //public ActionResult Index()
        //{
        //    return View();
        //}

        //// GET: ProductDetailsController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        //// GET: ProductDetailsController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        //// POST: ProductDetailsController/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(IFormCollection collection)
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

        //// GET: ProductDetailsController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: ProductDetailsController/Edit/5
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

        //// GET: ProductDetailsController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}
        // POST: ProductDetailsController/Create
        [HttpPost("{supplierId}")]
        //[ValidateAntiForgeryToken]
        public async Task<ProductDetailsDTO> AddProduct(int supplierId, [FromBody] ProductDetailsDTO productDetails)
        {
            try
            {
                return await _productDetailsBLL.AddProduct(supplierId, productDetails);
            }
            catch
            {
                return null;
            }
        }
        //// POST: ProductDetailsController/Delete/5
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
