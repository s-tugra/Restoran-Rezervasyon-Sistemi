using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class MasaController : Controller
    {
        // GET: Masa
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Create()
        {
            return View();
        }
        public ActionResult Edit(int id = 1)
        {
            ViewBag.MasaId = id;
            return View();
        }
    }
}