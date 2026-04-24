using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_10.Controllers
{
    public class ActionResultController : Controller
    {
        // GET: ActionResult
        // Used Lambda functions for single line functions for readability.
        public ActionResult Index() => View();

        public ContentResult GetContent() => Content("This is plain text returned via ContentResult.");

        public EmptyResult GetEmptyResult() => new EmptyResult(); 

        public JavaScriptResult GetJavaScript() => JavaScript("alert('JavaScriptResult Executed!');");

        public JsonResult GetJson() => Json(new { Status = "Success", Message = "JSON Data" }, JsonRequestBehavior.AllowGet);

        public FileContentResult GetFile()
        {
            byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes("File Content Data");
            return File(fileBytes, "text/plain", "demo.txt");
        }
    }
}