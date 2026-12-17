
﻿using System.Linq;

using System;
using System.Data.Entity;
using System.Linq;

using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class MenuController : Controller
    {
        private AppDbContext db = new AppDbContext();


        private bool AdminMi()
        {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        [HttpGet]
        public ActionResult Index()
        {
            var yayindakiUrunler = db.Menuler
                .Where(x => x.Durum == "Yayında")
                .OrderBy(x => x.Kategori)
                .ThenBy(x => x.UrunAdi)
                .ToList();

            return View(yayindakiUrunler);
        }

        [HttpGet]
        public ActionResult Yonetim(string arama, string kategori)
        {
            if (!AdminMi())

        public ActionResult Index()
        {
            var menuListesi = db.Menuler.ToList();
            return View(menuListesi);
        }

        public ActionResult Yonetim()
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }


            var sorgu = db.Menuler.AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string aranan = arama.Trim();
                sorgu = sorgu.Where(x => x.UrunAdi.Contains(aranan));
            }

            if (!string.IsNullOrWhiteSpace(kategori) && kategori != "Tüm kategoriler")
            {
                sorgu = sorgu.Where(x => x.Kategori == kategori);
            }

            ViewBag.Arama = arama;
            ViewBag.Kategori = kategori;

            var urunler = sorgu.OrderBy(x => x.Kategori).ThenBy(x => x.UrunAdi).ToList();
            return View(urunler);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!AdminMi())
             var menuListesi = db.Menuler.ToList();
            return View(menuListesi);
        }

        public ActionResult Create()
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult Create(Menu menu)
        {
            if (!AdminMi())

        public ActionResult Create(Menu menu)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                db.Menuler.Add(menu);
                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        public ActionResult Edit(int id = 1)
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }


            if (ModelState.IsValid)
            {
                db.Menuler.Add(menu);
                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!AdminMi())

            var urun = db.Menuler.Find(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            return View(urun);
        }

        [HttpPost]
        public ActionResult Edit(Menu menu)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                db.Entry(menu).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        public ActionResult Delete(int id = 1)
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }


            if (id == null)
            {
                return RedirectToAction("Yonetim");
            }

            var urun = db.Menuler.Find(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            return View(urun);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Menu menu)
        {
            if (!AdminMi())
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                var mevcutUrun = db.Menuler.Find(menu.Id);
                if (mevcutUrun == null)
                {
                    return HttpNotFound();
                }

                mevcutUrun.UrunAdi = menu.UrunAdi;
                mevcutUrun.Fiyat = menu.Fiyat;
                mevcutUrun.Kategori = menu.Kategori;
                mevcutUrun.Aciklama = menu.Aciklama;
                mevcutUrun.Durum = menu.Durum;

                db.SaveChanges();
                return RedirectToAction("Yonetim");
            }

            return View(menu);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (!AdminMi())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return RedirectToAction("Yonetim");
            }


            var urun = db.Menuler.Find(id);
            if (urun == null)
            {
                return HttpNotFound();
            }



            ViewBag.UrunId = id;

            return View(urun);
        }

        [HttpPost, ActionName("Delete")]

        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!AdminMi())

        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }

            var urun = db.Menuler.Find(id);
            if (urun != null)
            {

                bool siparisteVarMi = db.SiparisDetaylari.Any(x => x.MenuId == id);
                if (siparisteVarMi)
                {
                    urun.Durum = "Yayında değil";
                    TempData["MenuMesaj"] = "Bu ürün geçmiş siparişlerde bulunduğu için silinemedi, 'Yayında değil' durumuna alındı.";
                }
                else
                {
                    db.Menuler.Remove(urun);
                    TempData["MenuMesaj"] = "Ürün menüden silindi.";
                }


                db.Menuler.Remove(urun);

                db.SaveChanges();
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
