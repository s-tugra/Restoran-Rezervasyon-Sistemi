using System;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class AdminController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            DateTime bugun = DateTime.Today;
            DateTime yarin = bugun.AddDays(1);

            ViewBag.ToplamMasa = db.Masalar.Count();

            ViewBag.BugunkuRezervasyon = db.Rezervasyonlar.Count(
                x => x.Tarih >= bugun && x.Tarih < yarin
            );

            ViewBag.BekleyenSiparis = db.Siparisler.Count(
                x => x.Durum == "Bekliyor"
            );

            ViewBag.BugunkuHesap = db.Siparisler
                .Where(x => x.SiparisTarihi >= bugun && x.SiparisTarihi < yarin && x.Durum != "İptal edildi")
                .Sum(x => (decimal?)x.ToplamTutar) ?? 0;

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