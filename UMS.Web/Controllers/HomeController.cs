using Microsoft.AspNetCore.Mvc;

namespace UMS.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}