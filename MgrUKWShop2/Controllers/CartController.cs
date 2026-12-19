using MgrUKWShop2.DAL;
using MgrUKWShop2.Infrastructure;
using MgrUKWShop2.Models;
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

        public IActionResult RemoveFromCart(int id)
        {
            var (quantity, value) = cartManager.RemoveFromCart(HttpContext.Session, id);

            var model = new RemoveItemViewModel
            {
                itemId = id,
                itemQuantity = quantity, 
                itemValue= value,
                cartValue = cartManager.GetCartValue(HttpContext.Session)
            };


            return Json(model);
        }
    }
}
