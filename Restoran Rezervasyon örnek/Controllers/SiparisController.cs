using System;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class SiparisController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            ViewBag.Menuler = db.Menuler.ToList();

            var siparisler = db.Siparisler
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.SiparisTarihi)
                .ToList();

            return View(siparisler);
        }
        public ActionResult Yonetim()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var tumSiparisler = db.Siparisler
                .OrderByDescending(x => x.SiparisTarihi)
                .ToList();

            return View(tumSiparisler);
        }
        [HttpPost]
        public ActionResult Create(Siparis siparis)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (ModelState.IsValid)
            {
                siparis.KullaniciId = Convert.ToInt32(Session["KullaniciId"]);
                siparis.SiparisTarihi = DateTime.Now;

                if (string.IsNullOrEmpty(siparis.Durum))
                {
                    siparis.Durum = "Hazırlanıyor";
                }

                db.Siparisler.Add(siparis);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
     
        public ActionResult DurumGuncelle(int id, string durum)
        {
            if (Session["Rol"]?.ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var siparis = db.Siparisler.Find(id);
            if (siparis != null && !string.IsNullOrWhiteSpace(durum))
            {
                siparis.Durum = durum;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
