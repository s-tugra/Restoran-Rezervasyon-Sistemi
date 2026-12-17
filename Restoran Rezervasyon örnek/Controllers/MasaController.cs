
﻿using System.Linq;
﻿using System;
using System.Data.Entity;
using System.Linq;

using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class MasaController : Controller
    {
        private AppDbContext db = new AppDbContext();

        private bool AdminMi()
        {
            return Session["Rol"] != null && Session["Rol"].ToString() == "Admin";
        }

        [HttpGet]
        public ActionResult Index(string arama, string durum)
        {
            if (!AdminMi())
            {
                return RedirectToAction("Login", "Account");
            }

            var sorgu = db.Masalar.AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string aranan = arama.Trim();
                int masaNo;
                if (int.TryParse(aranan, out masaNo))
                {
                    sorgu = sorgu.Where(x => x.MasaNumarasi == masaNo || x.Bolum.Contains(aranan));
                }
                else
                {
                    sorgu = sorgu.Where(x => x.Bolum.Contains(aranan));
                }
            }

            if (!string.IsNullOrWhiteSpace(durum) && durum != "Tüm durumlar")
            {
                sorgu = sorgu.Where(x => x.Durum == durum);
            }

            ViewBag.Arama = arama;
            ViewBag.Durum = durum;

            var masalar = sorgu.OrderBy(x => x.MasaNumarasi).ToList();
            return View(masalar);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!AdminMi())
        public ActionResult Index()
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var masalar = db.Masalar.ToList();
            return View(masalar);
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
        public ActionResult Create(Masa masa)
        {
            if (!AdminMi())
        public ActionResult Create(Masa masa)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                db.Masalar.Add(masa);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(masa);
        }

        public ActionResult Edit(int id = 1)
        {
            if (Session["KullaniciId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (db.Masalar.Any(x => x.MasaNumarasi == masa.MasaNumarasi))
            {
                ModelState.AddModelError("", "Bu masa numarası zaten kayıtlı.");
            }

            if (ModelState.IsValid)
            {
                db.Masalar.Add(masa);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(masa);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!AdminMi())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return RedirectToAction("Index");
            }


            var masa = db.Masalar.Find(id);
            if (masa == null)
            {
                return HttpNotFound();
            }

            return View(masa);
        }

        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult Edit(Masa masa)
        {
            if (!AdminMi())

        public ActionResult Edit(Masa masa)
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }


            if (db.Masalar.Any(x => x.MasaNumarasi == masa.MasaNumarasi && x.Id != masa.Id))
            {
                ModelState.AddModelError("", "Bu masa numarası başka bir masada kayıtlı.");
            }

            if (ModelState.IsValid)
            {
                var mevcutMasa = db.Masalar.Find(masa.Id);
                if (mevcutMasa == null)
                {
                    return HttpNotFound();
                }

                mevcutMasa.MasaNumarasi = masa.MasaNumarasi;
                mevcutMasa.Kapasite = masa.Kapasite;
                mevcutMasa.Bolum = masa.Bolum;
                mevcutMasa.Durum = masa.Durum;


            if (ModelState.IsValid)
            {
                db.Entry(masa).State = EntityState.Modified;

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(masa);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!AdminMi())

        public ActionResult Delete(int id)
        {
            if (Session["KullaniciId"] == null)

            {
                return RedirectToAction("Login", "Account");
            }

            var masa = db.Masalar.Find(id);
            if (masa != null)
            {

                var bagliRezervasyonlar = db.Rezervasyonlar.Where(x => x.MasaId == id).ToList();
                foreach (var r in bagliRezervasyonlar)
                {
                    r.MasaId = null;
                }

                var bagliSiparisler = db.Siparisler.Where(x => x.MasaId == id).ToList();
                foreach (var s in bagliSiparisler)
                {
                    s.MasaId = null;
                }


                db.Masalar.Remove(masa);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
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
