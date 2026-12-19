using System.Linq;
using System.Web.Mvc;
using Restoran_Rezervasyon_örnek.Models;

namespace Restoran_Rezervasyon_örnek.Controllers {
    public class HomeController : Controller {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index() {
            var urunler = db.Menuler
                .Where(x => x.Durum == "Yayında")
                .OrderBy(x => x.Id)
                .Take(4)
                .ToList();

            return View(urunler);
        }

        public ActionResult About() {
            ViewBag.Message = "Sofra Restoran hakkında bilgiler.";
            return View();
        }

        public ActionResult Contact() {
            ViewBag.Message = "Sofra Restoran iletişim bilgileri.";
            return View();
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
