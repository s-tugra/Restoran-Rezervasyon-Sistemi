using System;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers {
    public class AdminController : Controller {
        private AppDbContext db = new AppDbContext();

        private bool AdminMi() {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        public ActionResult Index() {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            DateTime bugun = DateTime.Today;
            DateTime yarin = bugun.AddDays(1);

            ViewBag.ToplamMasa = db.Masalar.Count();

            ViewBag.BugunkuRezervasyon = db.Rezervasyonlar.Count(
                x => x.Tarih >= bugun && x.Tarih < yarin
            );

            ViewBag.HazirlananSiparis = db.Siparisler.Count(
                x => x.Durum == "Hazırlanıyor"
            );

            ViewBag.BugunkuHesap = db.Siparisler
                .Where(x => x.SiparisTarihi >= bugun && x.SiparisTarihi < yarin && x.Durum != "İptal edildi")
                .Sum(x => (decimal?)x.ToplamTutar) ?? 0;

            ViewBag.ToplamKullanici = db.Kullanicilar.Count();

            return View();
        }

        [HttpGet]
        public ActionResult Kullanicilar(string arama, string rol) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var sorgu = db.Kullanicilar.AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama)) {
                string aranan = arama.Trim();
                sorgu = sorgu.Where(x => x.AdSoyad.Contains(aranan) || x.KullaniciAdi.Contains(aranan));
            }

            if (!string.IsNullOrWhiteSpace(rol) && rol != "Tüm roller") {
                sorgu = sorgu.Where(x => x.Rol == rol);
            }

            ViewBag.Arama = arama;
            ViewBag.Rol = rol;

            var liste = sorgu.OrderBy(x => x.Id).ToList();
            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RolGuncelle(int id, string rol) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            int kendiId = Convert.ToInt32(Session["KullaniciId"]);
            var kullanici = db.Kullanicilar.Find(id);

            if (kullanici != null && kullanici.Id != kendiId && (rol == "Admin" || rol == "Kullanici")) {
                kullanici.Rol = rol;
                db.SaveChanges();
                TempData["KullaniciMesaj"] = kullanici.AdSoyad + " kullanıcısının rolü '" + rol + "' olarak güncellendi.";
            }

            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KullaniciSil(int id) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            int kendiId = Convert.ToInt32(Session["KullaniciId"]);
            var kullanici = db.Kullanicilar.Find(id);

            if (kullanici == null) {
                return RedirectToAction("Kullanicilar");
            }

            if (kullanici.Id == kendiId) {
                TempData["KullaniciHata"] = "Aktif oturumdaki kendi admin hesabınızı silemezsiniz.";
                return RedirectToAction("Kullanicilar");
            }

            var bagliRezervasyonlar = db.Rezervasyonlar.Where(x => x.KullaniciId == id).ToList();
            foreach (var r in bagliRezervasyonlar) {
                r.KullaniciId = null;
            }

            var bagliSiparisler = db.Siparisler.Where(x => x.KullaniciId == id).ToList();
            foreach (var s in bagliSiparisler) {
                s.KullaniciId = null;
            }

            db.Kullanicilar.Remove(kullanici);
            db.SaveChanges();

            TempData["KullaniciMesaj"] = kullanici.AdSoyad + " kullanıcısı silindi.";
            return RedirectToAction("Kullanicilar");
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
