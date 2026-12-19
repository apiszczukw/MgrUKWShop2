
using MgrUKWShop2.DAL;
using MgrUKWShop2.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace MgrUKWShop2.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        FilmsContext db;
        CartManager cartManager;

        public MenuViewComponent(FilmsContext db)
        {
            this.db = db;
            cartManager = new CartManager();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = db.Categories.ToList();

            ViewBag.CartQuantity = cartManager.GetCartQuantity(HttpContext.Session);

            return await Task.FromResult(View("_Menu", categories));
        }
    }
}
