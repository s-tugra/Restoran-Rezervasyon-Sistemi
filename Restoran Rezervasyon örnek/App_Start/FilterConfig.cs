using System.Web;
using System.Web.Mvc;

namespace Restoran_Rezervasyon_örnek
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
