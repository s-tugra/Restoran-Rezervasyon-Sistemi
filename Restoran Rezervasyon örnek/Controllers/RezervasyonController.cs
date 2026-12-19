using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers {
    public class RezervasyonController : Controller {
        private AppDbContext db = new AppDbContext();

        private bool AdminMi() {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        [HttpGet]
        public ActionResult Index(string arama, string durum) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var sorgu = db.Rezervasyonlar.Include(x => x.Masa).AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama)) {
                string aranan = arama.Trim();
                int masaNo;
                if (int.TryParse(aranan, out masaNo)) {
                    sorgu = sorgu.Where(x =>
                        x.AdSoyad.Contains(aranan) ||
                        x.Telefon.Contains(aranan) ||
                        (x.Masa != null && x.Masa.MasaNumarasi == masaNo)
                    );
                }
                else {
                    sorgu = sorgu.Where(x => x.AdSoyad.Contains(aranan) || x.Telefon.Contains(aranan));
                }
            }

            if (!string.IsNullOrWhiteSpace(durum) && durum != "Tüm durumlar") {
                if (durum == "Bekliyor") {
                    sorgu = sorgu.Where(x => x.Durum == "Bekliyor" || x.Durum == "Beklemede");
                }
                else {
                    sorgu = sorgu.Where(x => x.Durum == durum);
                }
            }

            ViewBag.Arama = arama;
            ViewBag.Durum = durum;
            ViewBag.Masalar = db.Masalar.OrderBy(x => x.MasaNumarasi).ToList();

            var liste = sorgu.OrderByDescending(x => x.Tarih).ThenByDescending(x => x.Id).ToList();
            return View(liste);
        }

        [HttpGet]
        public ActionResult Rezervasyonlarim() {
            if (Session["KullaniciId"] == null) {
                return RedirectToAction("Login", "Account");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            var liste = db.Rezervasyonlar
                .Include(x => x.Masa)
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.Tarih)
                .ThenByDescending(x => x.Id)
                .ToList();

            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IptalEt(int id) {
            if (Session["KullaniciId"] == null) {
                return RedirectToAction("Login", "Account");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            var rezervasyon = db.Rezervasyonlar.FirstOrDefault(x => x.Id == id && x.KullaniciId == kullaniciId);

            if (rezervasyon != null && (rezervasyon.Durum == "Bekliyor" || rezervasyon.Durum == "Beklemede")) {
                rezervasyon.Durum = "İptal edildi";

                if (rezervasyon.MasaId.HasValue) {
                    var masa = db.Masalar.Find(rezervasyon.MasaId.Value);
                    if (masa != null && masa.Durum == "Rezerve") {
                        masa.Durum = "Boş";
                    }
                }

                db.SaveChanges();
                TempData["RezervasyonMesaj"] = "Rezervasyonunuz iptal edildi.";
            }

            return RedirectToAction("Rezervasyonlarim");
        }

        [HttpGet]
        public ActionResult Create() {
            if (Session["KullaniciId"] == null) {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.VarsayilanAdSoyad = Session["AdSoyad"] != null ? Session["AdSoyad"].ToString() : "";
            ViewBag.Masalar = db.Masalar.Where(x => x.Bolum != "VIP").OrderBy(x => x.MasaNumarasi).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Rezervasyon rezervasyon) {
            if (Session["KullaniciId"] == null) {
                return RedirectToAction("Login", "Account");
            }

            rezervasyon.KullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            rezervasyon.Durum = "Bekliyor";
            ModelState.Remove("Durum");

            if (rezervasyon.Tarih.Date < DateTime.Today) {
                ModelState.AddModelError("", "Geçmiş bir tarih için rezervasyon oluşturulamaz.");
            }

            TimeSpan secilenSaat;
            if (string.IsNullOrWhiteSpace(rezervasyon.Saat) ||
                !TimeSpan.TryParse(rezervasyon.Saat, out secilenSaat) ||
                secilenSaat < new TimeSpan(10, 0, 0) ||
                secilenSaat > new TimeSpan(22, 0, 0)) {
                ModelState.AddModelError("Saat", "Rezervasyon saati 10:00 ile 22:00 arasında olmalıdır.");
            }

            DateTime secilenGun = rezervasyon.Tarih.Date;
            DateTime ertesiGun = secilenGun.AddDays(1);

            if (rezervasyon.MasaId.HasValue) {
                var secilenMasa = db.Masalar.Find(rezervasyon.MasaId.Value);
                if (secilenMasa == null) {
                    ModelState.AddModelError("MasaId", "Seçilen masa bulunamadı.");
                }
                else if (rezervasyon.KisiSayisi > secilenMasa.Kapasite) {
                    ModelState.AddModelError("KisiSayisi", "Masa " + secilenMasa.MasaNumarasi.ToString("D2") + " en fazla " + secilenMasa.Kapasite + " kişiliktir. Lütfen daha büyük bir masa seçin.");
                }

                bool cakismaVar = db.Rezervasyonlar.Any(x =>
                    x.MasaId == rezervasyon.MasaId &&
                    x.Tarih >= secilenGun && x.Tarih < ertesiGun &&
                    x.Saat == rezervasyon.Saat &&
                    x.Durum != "İptal edildi"
                );

                if (cakismaVar) {
                    ModelState.AddModelError("", "Seçtiğiniz masa bu tarih ve saatte doludur. Lütfen başka bir masa veya saat seçin.");
                }
            }
            else {
                var doluMasaIdleri = db.Rezervasyonlar
                    .Where(x => x.MasaId != null && x.Tarih >= secilenGun && x.Tarih < ertesiGun && x.Saat == rezervasyon.Saat && x.Durum != "İptal edildi")
                    .Select(x => x.MasaId.Value)
                    .ToList();

                var uygunMasa = db.Masalar
                    .Where(x => x.Bolum != "VIP" && x.Kapasite >= rezervasyon.KisiSayisi && !doluMasaIdleri.Contains(x.Id))
                    .OrderBy(x => x.Kapasite)
                    .ThenBy(x => x.MasaNumarasi)
                    .FirstOrDefault();

                if (uygunMasa != null) {
                    rezervasyon.MasaId = uygunMasa.Id;
                }
                else {
                    ModelState.AddModelError("", rezervasyon.KisiSayisi + " kişi için bu tarih ve saatte uygun kapasiteli boş masa bulunmamaktadır.");
                }
            }

            if (ModelState.IsValid) {
                db.Rezervasyonlar.Add(rezervasyon);
                db.SaveChanges();

                TempData["RezervasyonMesaj"] = "Rezervasyon talebiniz başarıyla alındı.";

                if (AdminMi()) {
                    return RedirectToAction("Index");
                }
                return RedirectToAction("Rezervasyonlarim");
            }

            ViewBag.VarsayilanAdSoyad = rezervasyon.AdSoyad;
            ViewBag.Masalar = db.Masalar.Where(x => x.Bolum != "VIP").OrderBy(x => x.MasaNumarasi).ToList();
            return View(rezervasyon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DurumGuncelle(int id, string durum, int? masaId) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var rezervasyon = db.Rezervasyonlar.Find(id);
            if (rezervasyon != null) {
                if (masaId.HasValue) {
                    var secilenMasa = db.Masalar.Find(masaId.Value);
                    if (secilenMasa != null && rezervasyon.KisiSayisi > secilenMasa.Kapasite) {
                        TempData["RezervasyonHata"] = "Masa " + secilenMasa.MasaNumarasi.ToString("D2") + " en fazla " + secilenMasa.Kapasite + " kişiliktir, " + rezervasyon.KisiSayisi + " kişilik rezervasyona atanamaz.";
                        return RedirectToAction("Index");
                    }
                }

                rezervasyon.Durum = durum;
                rezervasyon.MasaId = masaId;

                if (masaId.HasValue) {
                    var masa = db.Masalar.Find(masaId.Value);
                    if (masa != null) {
                        if (durum == "Onaylandı" && masa.Durum == "Boş") {
                            masa.Durum = "Rezerve";
                        }
                        else if (durum == "İptal edildi" && masa.Durum == "Rezerve") {
                            masa.Durum = "Boş";
                        }
                    }
                }

                db.SaveChanges();
                TempData["RezervasyonMesaj"] = "Rezervasyon güncellendi.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var rezervasyon = db.Rezervasyonlar.Find(id);
            if (rezervasyon != null) {
                db.Rezervasyonlar.Remove(rezervasyon);
                db.SaveChanges();
                TempData["RezervasyonMesaj"] = "Rezervasyon silindi.";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
