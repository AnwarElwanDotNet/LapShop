using Newtonsoft.Json;
using LapShop;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
namespace MyApp.Namespace
{
    public class OrderController : Controller
    {
        private IItems _ClsItems;
        public OrderController(IItems items)
        {
            _ClsItems = items;
        }
        // GET: OrderController
        public ActionResult Cart()
        {

            var CookiesData = HttpContext.Request.Cookies["Cart"];
            ShopingCart Cart = string.IsNullOrEmpty(CookiesData)
            ? new ShopingCart()
           : JsonConvert.DeserializeObject<ShopingCart>(CookiesData);


            return View(Cart);
        }

        public ActionResult AddToCart(int itemId)
        {
            
            ShopingCart Cart = HttpContext.Request.Cookies["Cart"] != null ?
            JsonConvert.DeserializeObject<ShopingCart>(HttpContext.Request.Cookies["Cart"])
            : new ShopingCart();

            var item = _ClsItems.EditById(itemId);
            if (item == null)
            {
                return NotFound();
            }

            var itemInList = Cart.listItems.FirstOrDefault(a => a.ItemId == itemId);
            if (itemInList != null)
            {
                itemInList.Qty++;
                itemInList.Total = itemInList.Qty * itemInList.Price;
            }
            else
            {
                Cart.listItems.Add(new ShopingCartItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    ImageName = item.ImageName,
                    Price = item.SalesPrice,
                    Qty = 1,
                    Total = item.SalesPrice
                });
            }
            Cart.Total = Cart.listItems.Sum(a => a.Total);
            HttpContext.Response.Cookies.Append("Cart",JsonConvert.SerializeObject(Cart));
            return RedirectToAction("Cart");
        }
    }
}
