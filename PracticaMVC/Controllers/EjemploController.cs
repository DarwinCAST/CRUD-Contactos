using Microsoft.AspNetCore.Mvc;

namespace PracticaMVC.Controllers
{
    public class EjemploController : Controller
    {
        public IActionResult Index()
        {
            return Content("Hola me llamo Darwin");
        }
        
        public IActionResult Age(int id)
        {
            return Content($"Hola Tengo: {id}");
        }

    }
}
