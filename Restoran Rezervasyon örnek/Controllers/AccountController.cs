using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string KullaniciAdi, string Sifre)
        {
            if (KullaniciAdi == "admin@sofra.com" && Sifre == "Sofra123!")
            {
                Session["KullaniciAdi"] = "Sofra Admin";
                Session["Rol"] = "Admin";

                return RedirectToAction("Index", "Admin");
            }

            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View();
        }
    }
}