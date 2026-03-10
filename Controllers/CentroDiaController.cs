using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FundacionRamseyer.Controllers
{
   [Authorize] 
public class CentroDiaController : Controller
{
    [AllowAnonymous] // El Index del CET ahora es público
    public IActionResult Index()
    {
        return View(); 
    }
}
}