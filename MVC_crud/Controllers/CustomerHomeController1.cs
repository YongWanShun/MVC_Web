using Microsoft.AspNetCore.Mvc;

namespace MVC_crud.Controllers
{
    public class CustomerHomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
