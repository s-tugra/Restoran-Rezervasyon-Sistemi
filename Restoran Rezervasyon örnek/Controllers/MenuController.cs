using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers {
    public class MenuController : Controller {
        private AppDbContext db = new AppDbContext();

        private bool AdminMi() {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        [HttpGet]
        public ActionResult Index(string sirala) {
            var sorgu = db.Menuler.Where(x => x.Durum == "Yayında");

            if (sirala == "artan") {
                sorgu = sorgu.OrderBy(x => x.Fiyat);
            }
            else if (sirala == "azalan") {
                sorgu = sorgu.OrderByDescending(x => x.Fiyat);
            }
            else {
                sorgu = sorgu.OrderBy(x => x.Kategori).ThenBy(x => x.Id);
            }

            ViewBag.Sirala = sirala;
            return View(sorgu.ToList());
        }

        [HttpGet]
        public ActionResult Details(int? id) {
            if (id == null) {
                return RedirectToAction("Index");
            }

            var urun = db.Menuler.Find(id);
            if (urun == null || urun.Durum != "Yayında") {
                return HttpNotFound();
            }

            return View(urun);
        }

        [HttpGet]
        public ActionResult Yonetim(string arama, string kategori) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var sorgu = db.Menuler.AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama)) {
                string aranan = arama.Trim();
                sorgu = sorgu.Where(x => x.UrunAdi.Contains(aranan));
            }

            if (!string.IsNullOrWhiteSpace(kategori) && kategori != "Tüm kategoriler") {
                if (kategori == "Çorba") {
                    sorgu = sorgu.Where(x => x.Kategori == "Çorba" || x.Kategori == "Çorbalar");
                }
                else if (kategori == "Başlangıç") {
                    sorgu = sorgu.Where(x => x.Kategori == "Başlangıç");
                }
                else if (kategori == "Ana yemek") {
                    sorgu = sorgu.Where(x => x.Kategori == "Ana yemek" || x.Kategori == "Ana Yemekler");
                }
                else if (kategori == "Tatlı") {
                    sorgu = sorgu.Where(x => x.Kategori == "Tatlı" || x.Kategori == "Tatlılar");
                }
                else if (kategori == "İçecek") {
                    sorgu = sorgu.Where(x => x.Kategori == "İçecek" || x.Kategori == "İçecekler");
                }
                else {
                    sorgu = sorgu.Where(x => x.Kategori == kategori);
                }
            }

            ViewBag.Arama = arama;
            ViewBag.Kategori = kategori;

            var urunler = sorgu.OrderBy(x => x.Kategori).ThenBy(x => x.UrunAdi).ToList();
            return View(urunler);
        }

        [HttpGet]
        public ActionResult Create() {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Menu menu) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid) {
                db.Menuler.Add(menu);
                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        [HttpGet]
        public ActionResult Edit(int? id) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            if (id == null) {
                return RedirectToAction("Yonetim");
            }

            var urun = db.Menuler.Find(id);
            if (urun == null) {
                return HttpNotFound();
            }

            return View(urun);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Menu menu) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid) {
                var mevcutUrun = db.Menuler.Find(menu.Id);
                if (mevcutUrun == null) {
                    return HttpNotFound();
                }

                mevcutUrun.UrunAdi = menu.UrunAdi;
                mevcutUrun.Fiyat = menu.Fiyat;
                mevcutUrun.Kategori = menu.Kategori;
                mevcutUrun.Aciklama = menu.Aciklama;
                mevcutUrun.Durum = menu.Durum;
                if (!string.IsNullOrWhiteSpace(menu.ResimYolu)) {
                    mevcutUrun.ResimYolu = menu.ResimYolu.Trim();
                }

                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        [HttpGet]
        public ActionResult Delete(int? id) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            if (id == null) {
                return RedirectToAction("Yonetim");
            }

            var urun = db.Menuler.Find(id);
            if (urun == null) {
                return HttpNotFound();
            }

            return View(urun);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var urun = db.Menuler.Find(id);
            if (urun != null) {
                bool siparisteVarMi = db.SiparisDetaylari.Any(x => x.MenuId == id);
                if (siparisteVarMi) {
                    urun.Durum = "Yayında değil";
                    TempData["MenuMesaj"] = "Bu ürün geçmiş siparişlerde bulunduğu için silinemedi, 'Yayında değil' durumuna alındı.";
                }
                else {
                    db.Menuler.Remove(urun);
                    TempData["MenuMesaj"] = "Ürün menüden silindi.";
                }

                db.SaveChanges();
            }

            return RedirectToAction("Yonetim");
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
