using Microsoft.AspNetCore.Mvc;

namespace MVC_TASK.Controllers
{
    public class Productscontroller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
