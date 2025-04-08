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

    public class SuppliersProductsController : Controller
    {

        private readonly ISuppliersProductsBLL _suppliersProductsBLL;

        public SuppliersProductsController(ISuppliersProductsBLL suppliersProductsBLL)
        {
            _suppliersProductsBLL = suppliersProductsBLL;
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]

        public async Task<SuppliersProductsDTO> AddSuppliersProducts([FromBody] SuppliersProductsDTO suppliersProducts)
        {
            try
            {
                return await _suppliersProductsBLL.AddSuppliersProducts(suppliersProducts);
            }
            catch
            {
                return null;
            }
        }

        // GET: SuppliersProductsController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        // GET: SuppliersProductsController/Details/5
        [HttpGet("{supplierId}")]
        public async Task<List<SuppliersProductsDTO>> GetSupplierProductsById(int supplierId)
        {
           return await _suppliersProductsBLL.GetSupplierProductsById(supplierId);
        }

        //// GET: SuppliersProductsController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        //// POST: SuppliersProductsController/Create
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

        //// GET: SuppliersProductsController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: SuppliersProductsController/Edit/5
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

        //// GET: SuppliersProductsController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: SuppliersProductsController/Delete/5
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
