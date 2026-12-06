using MgrUKWShop2.DAL;
using MgrUKWShop2.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace MgrUKWShop2.Controllers
{
    public class CartController : Controller
    {
        CartManager cartManager;
        FilmsContext db;

        public CartController(FilmsContext db)
        {
            cartManager = new();
            this.db = db;
        }

        public IActionResult Index()
        {
            ViewBag.total = cartManager.GetCartValue(HttpContext.Session);

            var cart = cartManager.GetItems(HttpContext.Session);

            return View(cart);
        }


        public IActionResult AddToCart(int id)
        {
            cartManager.AddToCart(HttpContext.Session, id, db);

            return RedirectToAction("Index");
        }
    }
}
