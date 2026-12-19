using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers  {
    public class AccountController : Controller  {
        private AppDbContext db = new AppDbContext();

        private string SifreHashle(string sifre) {
            using (var sha = SHA256.Create()) {
                byte[] bytes = Encoding.UTF8.GetBytes(sifre);
                byte[] hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        [HttpGet]
        public ActionResult Login() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string KullaniciAdi, string Sifre) {
            if (string.IsNullOrWhiteSpace(KullaniciAdi) || string.IsNullOrWhiteSpace(Sifre)) {
                ModelState.AddModelError("", "Kullanıcı adı ve şifre boş bırakılamaz.");
                return View();
            }

            string ad = KullaniciAdi.Trim();
            string hashliSifre = SifreHashle(Sifre);
            var kullanici = db.Kullanicilar.FirstOrDefault(x =>
                x.KullaniciAdi == ad && (x.Sifre == hashliSifre || x.Sifre == Sifre)
            );

            if (kullanici != null) {
                Session["KullaniciId"] = kullanici.Id;
                Session["AdSoyad"] = kullanici.AdSoyad;
                Session["KullaniciAdi"] = kullanici.KullaniciAdi;
                Session["Rol"] = kullanici.Rol;

                if (kullanici.Rol == "Admin") {
                    return RedirectToAction("Index", "Admin");
                }
                else {
                    return RedirectToAction("Index", "Kullanici");
                }
            }

            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View();
        }

        [HttpGet]
        public ActionResult Register() {
            if (Session["KullaniciId"] != null) {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Kullanici kullanici, string SifreTekrar) {
            kullanici.Rol = "Kullanici";
            ModelState.Remove("Rol");

            if (string.IsNullOrWhiteSpace(SifreTekrar) || kullanici.Sifre != SifreTekrar) {
                ModelState.AddModelError("SifreTekrar", "Şifreler birbiriyle uyuşmuyor.");
            }

            if (!string.IsNullOrWhiteSpace(kullanici.KullaniciAdi)) {
                string ad = kullanici.KullaniciAdi.Trim();
                if (db.Kullanicilar.Any(x => x.KullaniciAdi == ad)) {
                    ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kayıtlı.");
                }
                kullanici.KullaniciAdi = ad;
            }

            if (ModelState.IsValid) {
                kullanici.AdSoyad = kullanici.AdSoyad.Trim();
                kullanici.Sifre = SifreHashle(kullanici.Sifre);
                db.Kullanicilar.Add(kullanici);
                db.SaveChanges();

                TempData["KayitMesaj"] = "Kaydınız oluşturuldu. Şimdi giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }

            return View(kullanici);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout() {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
