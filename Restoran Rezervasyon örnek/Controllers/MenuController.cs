using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class MenuController : Controller
    {
        // GET: Menu
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Yonetim()
        {
            return View();
        }
        public ActionResult Create()
        {
            return View();
        }
        public ActionResult Edit(int id = 1)
        {
            return View();
        }
        public ActionResult Delete(int id = 1)
        {
            ViewBag.UrunId = id;
            return View();
        }
    }
}