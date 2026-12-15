using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class MenuController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            var menuListesi = db.Menuler.ToList();
            return View(menuListesi);
        }

        public ActionResult Yonetim()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var menuListesi = db.Menuler.ToList();
            return View(menuListesi);
        }

        public ActionResult Create()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Create(Menu menu)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                db.Menuler.Add(menu);
                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        public ActionResult Edit(int id = 1)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var urun = db.Menuler.Find(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            return View(urun);
        }

        [HttpPost]
        public ActionResult Edit(Menu menu)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                db.Entry(menu).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        public ActionResult Delete(int id = 1)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var urun = db.Menuler.Find(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            ViewBag.UrunId = id;
            return View(urun);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var urun = db.Menuler.Find(id);
            if (urun != null)
            {
                db.Menuler.Remove(urun);
                db.SaveChanges();
            }

            return RedirectToAction("Yonetim");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
