using System;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class KullaniciController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (Session["Rol"] != null && Session["Rol"].ToString() == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            DateTime bugun = DateTime.Today;

            ViewBag.AdSoyad = Session["AdSoyad"] != null ? Session["AdSoyad"].ToString() : "";

            ViewBag.YaklasanRezervasyon = db.Rezervasyonlar
                .Where(x => x.KullaniciId == kullaniciId && x.Tarih >= bugun && x.Durum != "İptal edildi")
                .OrderBy(x => x.Tarih)
                .ThenBy(x => x.Saat)
                .FirstOrDefault();

            ViewBag.SiparisSayisi = db.Siparisler.Count(x => x.KullaniciId == kullaniciId);

            ViewBag.SonSiparis = db.Siparisler
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.SiparisTarihi)
                .FirstOrDefault();

            return View();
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