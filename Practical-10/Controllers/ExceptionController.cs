using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_10.Controllers
{
    public class ExceptionController : Controller
    {
        // GET: Exception
        [HandleError(ExceptionType = typeof(DivideByZeroException), View = "DivideByZeroError")]
        public ActionResult Index()
        {
            int x = 10;
            int y = 0;
            int result = x / y;
            return Content($"Result: {result}");
        }
    }
}