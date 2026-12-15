using System;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class RezervasyonController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            string rol = Session["Rol"] != null ? Session["Rol"].ToString() : "";

            if (rol == "Admin")
            {
                var tumRezervasyonlar = db.Rezervasyonlar
                    .OrderByDescending(x => x.Tarih)
                    .ToList();
                return View(tumRezervasyonlar);
            }

            var kullaniciRezervasyonlari = db.Rezervasyonlar
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(kullaniciRezervasyonlari);
        }

        public ActionResult Create()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Masalar = db.Masalar.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Rezervasyon rezervasyon)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                rezervasyon.KullaniciId = Convert.ToInt32(Session["KullaniciId"]);

                if (string.IsNullOrEmpty(rezervasyon.Durum))
                {
                    rezervasyon.Durum = "Onay Bekliyor";
                }

                db.Rezervasyonlar.Add(rezervasyon);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Masalar = db.Masalar.ToList();
            return View(rezervasyon);
        }

        public ActionResult Iptal(int id)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var rezervasyon = db.Rezervasyonlar.Find(id);
            if (rezervasyon == null)
            {
                return HttpNotFound();
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            string rol = Session["Rol"] != null ? Session["Rol"].ToString() : "";

            if (rezervasyon.KullaniciId == kullaniciId || rol == "Admin")
            {
                rezervasyon.Durum = "İptal edildi";
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult DurumGuncelle(int id, string durum)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var rezervasyon = db.Rezervasyonlar.Find(id);
            if (rezervasyon != null && !string.IsNullOrEmpty(durum))
            {
                rezervasyon.Durum = durum;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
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
