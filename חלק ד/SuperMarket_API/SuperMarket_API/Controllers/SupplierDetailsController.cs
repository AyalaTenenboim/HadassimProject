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

    public class SupplierDetailsController : Controller
    {
        private readonly ISupplierDetailsBLL _supplierDetailsBLL;

        public SupplierDetailsController(ISupplierDetailsBLL supplierDetailsBLL)
        {
            _supplierDetailsBLL = supplierDetailsBLL;
        }

        // GET: SupplierDetailsController
        [HttpGet("{companyName}/{phoneNumber}")]
        public async Task<SupplierDetailsDTO> GetSupplierDetailsByNameAndPhone(string companyName, string phoneNumber)
        {
            return await _supplierDetailsBLL.GetSupplierDetailsByNameAndPhone(companyName, phoneNumber);
        }

        [HttpGet]
        public async Task<List<SupplierDetailsDTO>> GetAllSupplierDetails()
        {
            return await _supplierDetailsBLL.GetAllSupplierDetails();
        }
        //// GET: SupplierDetailsController/Details/5
        ////public ActionResult Details(int id)
        ////{
        ////    return View();
        ////}

        ////// GET: SupplierDetailsController/Create
        ////public ActionResult Create()
        ////{
        ////    return View();
        ////}

        // POST: SupplierDetailsController/Create
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<SupplierDetailsDTO> AddSupplier([FromBody] SupplierDetailsDTO supplierDetails)
        {
            try
            {
                return await _supplierDetailsBLL.AddSupplier(supplierDetails);
            }
            catch
            {
                return null;
            }
        }

        //// GET: SupplierDetailsController/Edit/5
        ////public ActionResult Edit(int id)
        ////{
        ////    return View();
        ////}

        //// POST: SupplierDetailsController/Edit/5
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

        ////// GET: SupplierDetailsController/Delete/5
        ////public ActionResult Delete(int id)
        ////{
        ////    return View();
        ////}

        //// POST: SupplierDetailsController/Delete/5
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
