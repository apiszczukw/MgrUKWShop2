using Microsoft.AspNetCore.Mvc;

namespace MgrUKWShop2.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
