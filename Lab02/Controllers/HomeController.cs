using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab02.Controllers
{
    public class HomeController : Controller
    {
         public ActionResult Index()
            {
                ViewData["messageVD"] = "Dữ liệu lưu trong ViewData";
                ViewBag.messageVB = "Dữ liệu lưu trong ViewBag";
                TempData["messageTD"] = "Dữ liệu lưu trong TempData";
                return View();
            }

    }
}