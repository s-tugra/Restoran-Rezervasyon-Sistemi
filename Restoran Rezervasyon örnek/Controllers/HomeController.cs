using System.Web.Mvc;

namespace Restoran_Rezervasyon_örnek.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Sofra Restoran hakkında bilgiler.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Sofra Restoran iletişim bilgileri.";
            return View();
        }
    }
}