using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;
using Restoran_Rezervasyon_örnek.ViewModels;

namespace Restoran_Rezervasyon_örnek.Controllers {
    public class SiparisController : Controller {
        private AppDbContext db = new AppDbContext();

        private bool AdminMi() {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        private List<SepetKalemi> SepetiGetir() {
            var sepet = Session["Sepet"] as List<SepetKalemi>;
            if (sepet == null) {
                sepet = new List<SepetKalemi>();
                Session["Sepet"] = sepet;
            }
            return sepet;
        }

        [HttpGet]
        public ActionResult Index() {
            var sepet = SepetiGetir();
            ViewBag.Masalar = db.Masalar.OrderBy(x => x.MasaNumarasi).ToList();

            if (Session["KullaniciId"] != null) {
                int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
                ViewBag.GecmisSiparisler = db.Siparisler
                    .Include(x => x.SiparisDetaylari.Select(d => d.Menu))
                    .Include(x => x.Masa)
                    .Where(x => x.KullaniciId == kullaniciId)
                    .OrderByDescending(x => x.SiparisTarihi)
                    .Take(10)
                    .ToList();
            }

            return View(sepet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SepeteEkle(int menuId, int adet = 1) {
            if (Session["KullaniciId"] == null) {
                TempData["SiparisHata"] = "Sepete ürün eklemek için önce hesabına giriş yapmalısın.";
                return RedirectToAction("Login", "Account");
            }

            if (adet < 1) {
                adet = 1;
            }
            if (adet > 20) {
                adet = 20;
            }

            var urun = db.Menuler.Find(menuId);
            if (urun != null && urun.Durum == "Yayında") {
                var sepet = SepetiGetir();
                var mevcut = sepet.FirstOrDefault(x => x.MenuId == menuId);

                if (mevcut != null) {
                    mevcut.Adet += adet;
                    if (mevcut.Adet > 100) {
                        mevcut.Adet = 100;
                    }
                }
                else {
                    sepet.Add(new SepetKalemi {
                        MenuId = urun.Id,
                        UrunAdi = urun.UrunAdi,
                        Kategori = urun.Kategori,
                        Aciklama = urun.Aciklama,
                        BirimFiyat = urun.Fiyat,
                        Adet = adet
                    });
                }

                Session["Sepet"] = sepet;
                TempData["SepetMesaj"] = urun.UrunAdi + " sepete eklendi.";
            }

            return RedirectToAction("Index", "Menu");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdetGuncelle(int menuId, int adet) {
            var sepet = SepetiGetir();
            var kalem = sepet.FirstOrDefault(x => x.MenuId == menuId);

            if (kalem != null) {
                if (adet <= 0) {
                    sepet.Remove(kalem);
                }
                else {
                    if (adet > 100) {
                        adet = 100;
                        TempData["SiparisHata"] = "Bir üründen en fazla 100 adet sipariş verilebilir.";
                    }
                    kalem.Adet = adet;
                }
                Session["Sepet"] = sepet;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SepettenSil(int menuId) {
            var sepet = SepetiGetir();
            var kalem = sepet.FirstOrDefault(x => x.MenuId == menuId);
            if (kalem != null) {
                sepet.Remove(kalem);
                Session["Sepet"] = sepet;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SiparisOlustur(int? masaId) {
            if (Session["KullaniciId"] == null) {
                TempData["SiparisHata"] = "Sipariş oluşturmak için önce hesabına giriş yapmalısın.";
                return RedirectToAction("Login", "Account");
            }

            var sepet = SepetiGetir();
            if (sepet == null || !sepet.Any()) {
                TempData["SiparisHata"] = "Sepetiniz boş. Önce menüden ürün ekleyin.";
                return RedirectToAction("Index");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            decimal toplamTutar = 0;
            var detaylar = new List<SiparisDetay>();
            var kaldirilacaklar = new List<SepetKalemi>();

            foreach (var kalem in sepet) {
                var urun = db.Menuler.Find(kalem.MenuId);
                if (urun != null && urun.Durum == "Yayında") {
                    toplamTutar += urun.Fiyat * kalem.Adet;
                    detaylar.Add(new SiparisDetay {
                        MenuId = urun.Id,
                        Adet = kalem.Adet,
                        BirimFiyat = urun.Fiyat
                    });
                }
                else {
                    kaldirilacaklar.Add(kalem);
                }
            }

            if (kaldirilacaklar.Any()) {
                foreach (var k in kaldirilacaklar) {
                    sepet.Remove(k);
                }
                Session["Sepet"] = sepet;
                TempData["SiparisHata"] = "Sepetinizdeki yayında olmayan ürünler çıkarıldı. Lütfen sepetinizi kontrol edip tekrar deneyin.";
                return RedirectToAction("Index");
            }

            if (!detaylar.Any()) {
                TempData["SiparisHata"] = "Sepetteki ürünler bulunamadı.";
                return RedirectToAction("Index");
            }

            var yeniSiparis = new Siparis {
                KullaniciId = kullaniciId,
                MasaId = masaId,
                SiparisTarihi = DateTime.Now,
                ToplamTutar = toplamTutar,
                Durum = "Hazırlanıyor",
                SiparisDetaylari = detaylar
            };

            db.Siparisler.Add(yeniSiparis);
            db.SaveChanges();

            Session["Sepet"] = null;
            TempData["SiparisMesaj"] = "Siparişiniz başarıyla oluşturuldu! Sipariş No: #" + yeniSiparis.Id;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Yonetim(string arama, string durum) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var tumSiparisler = db.Siparisler
                .Include(x => x.Kullanici)
                .Include(x => x.Masa)
                .Include(x => x.SiparisDetaylari.Select(d => d.Menu))
                .OrderByDescending(x => x.SiparisTarihi)
                .ToList();

            var filtrelenen = tumSiparisler.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(arama)) {
                string aranan = arama.Trim().ToLowerInvariant();
                filtrelenen = filtrelenen.Where(x =>
                    x.Id.ToString().Contains(aranan) ||
                    (x.Kullanici != null && x.Kullanici.AdSoyad.ToLowerInvariant().Contains(aranan))
                );
            }

            if (!string.IsNullOrWhiteSpace(durum) && durum != "Tüm durumlar") {
                filtrelenen = filtrelenen.Where(x => x.Durum == durum);
            }

            var satirlar = filtrelenen.Select(s => new SiparisSatirViewModel {
                SiparisId = s.Id,
                MusteriAdi = s.Kullanici != null ? s.Kullanici.AdSoyad : "Misafir",
                MasaBilgisi = s.Masa != null ? "Masa " + s.Masa.MasaNumarasi.ToString("D2") : "Gel-Al",
                SiparisTarihi = s.SiparisTarihi,
                ToplamUrunAdedi = s.SiparisDetaylari != null ? s.SiparisDetaylari.Sum(d => d.Adet) : 0,
                UrunOzeti = s.SiparisDetaylari != null
                    ? string.Join(", ", s.SiparisDetaylari.Select(d => (d.Menu != null ? d.Menu.UrunAdi : "Ürün") + " x" + d.Adet))
                    : "",
                ToplamTutar = s.ToplamTutar,
                Durum = s.Durum
            }).ToList();

            var model = new SiparisIstatistikViewModel {
                ToplamSiparis = tumSiparisler.Count,
                HazirlaniyorSayisi = tumSiparisler.Count(x => x.Durum == "Hazırlanıyor"),
                TamamlandiSayisi = tumSiparisler.Count(x => x.Durum == "Tamamlandı"),
                IptalSayisi = tumSiparisler.Count(x => x.Durum == "İptal edildi"),
                Arama = arama,
                SeciliDurum = durum,
                Siparisler = satirlar
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DurumGuncelle(int id, string durum) {
            if (!AdminMi()) {
                return RedirectToAction("Login", "Account");
            }

            var siparis = db.Siparisler.Find(id);
            if (siparis != null && (durum == "Hazırlanıyor" || durum == "Tamamlandı" || durum == "İptal edildi")) {
                siparis.Durum = durum;
                db.SaveChanges();
                TempData["SiparisYonetimMesaj"] = "#" + id + " numaralı siparişin durumu '" + durum + "' olarak güncellendi.";
                TempData["SiparisYonetimMesajTipi"] = durum == "İptal edildi" ? "alert-danger" : "alert-success";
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
