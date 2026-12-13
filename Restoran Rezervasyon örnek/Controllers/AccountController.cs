using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers {
    public class AccountController : Controller {
        private AppDbContext db = new AppDbContext();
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
            var kullanici = db.Kullanicilar.FirstOrDefault( x => x.KullaniciAdi == KullaniciAdi && x.Sifre == Sifre);

            if (kullanici != null) { 
            
                Session["KullaniciId"] = kullanici.Id;
                Session["AdSoyad"] = kullanici.AdSoyad;
                Session["KullaniciAdi"] = kullanici.KullaniciAdi;
                Session["Rol"] = kullanici.Rol;

                if (kullanici.Rol == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Kullanici");
                }
            }

            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View();
        }
        [HttpGet]
        public ActionResult Logout(){
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing){
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

















    
