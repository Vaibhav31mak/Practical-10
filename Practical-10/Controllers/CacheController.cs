using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_10.Controllers
{
    public class CacheController : Controller
    {
        // GET: Cache
        [OutputCache(Duration = 300, VaryByParam = "none")]
        public ActionResult Index()
        {
            ViewBag.CurrentlyCachedTime = DateTime.Now.ToString();
            return View();
        }
    }
}