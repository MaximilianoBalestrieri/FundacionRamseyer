using Microsoft.AspNetCore.Mvc;

namespace FundacionRamseyer.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string usuario, string password)
        {
            // Aquí irá la lógica de validación más adelante
            return View();
        }
    }
}