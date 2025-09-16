using System.Web.Mvc;

namespace CreditRepair.Web.Controllers
{
    public class HomeController : Controller
    {
        public string Index()
        {
            ViewBag.Title = "Home Page";

            return "API Application Only";
        }
    }
}
