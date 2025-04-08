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
    public class OwnerSuperMarketController : Controller
    {

        private readonly IOwnerSuperMarketBLL _ownerSuperMarketBLL;

        public OwnerSuperMarketController(IOwnerSuperMarketBLL ownerSuperMarketBLL)
        {
            _ownerSuperMarketBLL = ownerSuperMarketBLL;
        }


        // GET: OwnerSuperMarketController

        [HttpGet("{ownerSuperMarketName}/{ownerSuperMarketphone}")]
        public async Task<OwnerSuperMarketDTO> GetOwnerSuperMarketByNameAndPhone(string ownerSuperMarketName, string ownerSuperMarketphone)
        {
            return await _ownerSuperMarketBLL.GetOwnerSuperMarketByNameAndPhone(ownerSuperMarketName, ownerSuperMarketphone);
        }








        //public ActionResult Index()
        //{
        //    return View();
        //}

        //// GET: OwnerSuperMarketController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        //// GET: OwnerSuperMarketController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        //// POST: OwnerSuperMarketController/Create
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

        //// GET: OwnerSuperMarketController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: OwnerSuperMarketController/Edit/5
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

        //// GET: OwnerSuperMarketController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: OwnerSuperMarketController/Delete/5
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
