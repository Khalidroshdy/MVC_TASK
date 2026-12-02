using Microsoft.AspNetCore.Mvc;
using MVC_TASK.Models;

namespace MVC_TASK.Controllers
{
    public class Productscontroller : Controller
    {
        public ViewResult Index()
        {
            return View();
        }
        public JsonResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop" },
                new Product { Id = 2, Name = "Keyboard" },
                new Product { Id = 3, Name = "Mouse" }
            };

            return Json(products);
            // if we wanted to return not found we should impliment IActionResult interface
        }
        public RedirectToActionResult redirect()
        {
            return RedirectToAction(nameof(GetProducts));
               
            
        }
        public ContentResult Content()
        {
            return Content("Hello from Content Result");
            //and if we wanted ton make it as HTML text we can do this(<h1>"Hello from Content Result"<h1/>,text/html)
        }
        public RedirectResult RedirectFacebook()
        {
            return Redirect("https://www.facebook.com");
        }

    }
}
