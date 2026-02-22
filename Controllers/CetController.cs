using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FundacionRamseyer.Controllers
{
   [Authorize] 
public class CetController : Controller
{
    [AllowAnonymous] // El Index del CET ahora es público
    public IActionResult Index()
    {
        return View(); 
    }

    // La Aplicación sigue pidiendo contraseña
    public IActionResult Aplicacion()
    {
        return View();
    }
}
}