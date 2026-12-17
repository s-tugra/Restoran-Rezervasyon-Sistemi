using System;

using System.Collections.Generic;
using System.Data.Entity;

using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class SiparisController : Controller
    {
        private AppDbContext db = new AppDbContext();


        private bool AdminMi()
        {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        private List<SepetKalemi> SepetiGetir()
        {
            var sepet = Session["Sepet"] as List<SepetKalemi>;
            if (sepet == null)
            {
                sepet = new List<SepetKalemi>();
                Session["Sepet"] = sepet;
            }
            return sepet;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var sepet = SepetiGetir();
            ViewBag.Masalar = db.Masalar.Where(x => x.Durum != "Bakımda").OrderBy(x => x.MasaNumarasi).ToList();

            if (Session["KullaniciId"] != null)
            {
                int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
                ViewBag.GecmisSiparisler = db.Siparisler
                    .Include(x => x.SiparisDetaylari)
                    .Include(x => x.Masa)
                    .Where(x => x.KullaniciId == kullaniciId)
                    .OrderByDescending(x => x.SiparisTarihi)
                    .Take(5)
                    .ToList();
            }

            return View(sepet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SepeteEkle(int menuId)
        {
            var urun = db.Menuler.Find(menuId);
            if (urun != null && urun.Durum == "Yayında")
            {
                var sepet = SepetiGetir();
                var mevcut = sepet.FirstOrDefault(x => x.MenuId == menuId);

                if (mevcut != null)
                {
                    mevcut.Adet++;
                }
                else
                {
                    sepet.Add(new SepetKalemi
                    {
                        MenuId = urun.Id,
                        UrunAdi = urun.UrunAdi,
                        Kategori = urun.Kategori,
                        Aciklama = urun.Aciklama,
                        BirimFiyat = urun.Fiyat,
                        Adet = 1
                    });
                }

                Session["Sepet"] = sepet;
                TempData["SepetMesaj"] = urun.UrunAdi + " sepete eklendi.";
            }

            return RedirectToAction("Index", "Menu");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdetGuncelle(int menuId, int adet)
        {
            var sepet = SepetiGetir();
            var kalem = sepet.FirstOrDefault(x => x.MenuId == menuId);

            if (kalem != null)
            {
                if (adet <= 0)
                {
                    sepet.Remove(kalem);
                }
                else
                {
                    kalem.Adet = adet;
                }
                Session["Sepet"] = sepet;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SepettenSil(int menuId)
        {
            var sepet = SepetiGetir();
            var kalem = sepet.FirstOrDefault(x => x.MenuId == menuId);
            if (kalem != null)
            {
                sepet.Remove(kalem);
                Session["Sepet"] = sepet;
            }

            return RedirectToAction("Index");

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SiparisOlustur(int? masaId)
        {
            if (Session["KullaniciId"] == null)
            {
                TempData["SiparisHata"] = "Sipariş oluşturmak için önce hesabına giriş yapmalısın.";
                return RedirectToAction("Login", "Account");
            }

            var sepet = SepetiGetir();
            if (sepet == null || !sepet.Any())
            {
                TempData["SiparisHata"] = "Sepetiniz boş. Önce menüden ürün ekleyin.";
                return RedirectToAction("Index");
            }

            int kullaniciId = Convert.ToInt32(Session["KullaniciId"]);
            decimal toplamTutar = 0;
            var detaylar = new List<SiparisDetay>();

            foreach (var kalem in sepet)
            {
                var urun = db.Menuler.Find(kalem.MenuId);
                if (urun != null)
                {
                    toplamTutar += urun.Fiyat * kalem.Adet;
                    detaylar.Add(new SiparisDetay
                    {
                        MenuId = urun.Id,
                        Adet = kalem.Adet,
                        BirimFiyat = urun.Fiyat
                    });
                }
            }

            if (!detaylar.Any())
            {
                TempData["SiparisHata"] = "Sepetteki ürünler bulunamadı.";
                return RedirectToAction("Index");
            }

            var yeniSiparis = new Siparis
            {
                KullaniciId = kullaniciId,
                MasaId = masaId,
                SiparisTarihi = DateTime.Now,
                ToplamTutar = toplamTutar,
                Durum = "Bekliyor",
                SiparisDetaylari = detaylar
            };

            db.Siparisler.Add(yeniSiparis);
            db.SaveChanges();

            Session["Sepet"] = null;
            TempData["SiparisMesaj"] = "Siparişiniz başarıyla oluşturuldu! Sipariş No: #" + yeniSiparis.Id;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Yonetim()
        {

            if (!AdminMi())

            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }


            var siparisler = db.Siparisler
                .Include(x => x.Kullanici)
                .Include(x => x.Masa)
                .Include(x => x.SiparisDetaylari.Select(d => d.Menu))
                .OrderByDescending(x => x.SiparisTarihi)
                .ToList();

            ViewBag.BekleyenSayisi = siparisler.Count(x => x.Durum == "Bekliyor");
            ViewBag.HazirlaniyorSayisi = siparisler.Count(x => x.Durum == "Hazırlanıyor");
            ViewBag.TamamlandiSayisi = siparisler.Count(x => x.Durum == "Tamamlandı");

            return View(siparisler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DurumGuncelle(int id, string durum)
        {
            if (!AdminMi())
            {
                return RedirectToAction("Login", "Account");
            }

            var siparis = db.Siparisler.Find(id);
            if (siparis != null && !string.IsNullOrWhiteSpace(durum))
            {
                siparis.Durum = durum;
                db.SaveChanges();
                TempData["SiparisYonetimMesaj"] = "#" + id + " numaralı siparişin durumu '" + durum + "' olarak güncellendi.";
            }

            return RedirectToAction("Yonetim");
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
        public ActionResult DurumGuncelle(

