using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FundacionRamseyer.Controllers
{
    [Authorize] // Solo permite entrar si está logueado
    public class AplicacionController : Controller
    {
        // El nombre del método debe ser igual al del RedirectToAction
        public IActionResult Aplicacion() 
        {
            return View(); 
        }
    }
}