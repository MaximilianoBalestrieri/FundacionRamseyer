using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using FundacionRamseyer.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
namespace FundacionRamseyer.Controllers
{
     public class LoginController : Controller
    {
        private readonly ConexionDB conexionDB;

        public LoginController(ConexionDB conexion)
        {
            this.conexionDB = conexion;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Vista del login
        }

    [HttpPost]
public async Task<IActionResult> Login(string usuario, string password)
{
    var user = conexionDB.BuscarUsuario(usuario, password); 

    if (user != null)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UsuarioNombre),
            new Claim(ClaimTypes.Role, user.Rol),
        };

        var identity = new ClaimsIdentity(claims, "MiCookieAuth");
        var principal = new ClaimsPrincipal(identity);

        // --- AGREGAMOS ESTO: Propiedades de la cookie ---
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true, // La cookie persiste aunque cierres el navegador
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        // Pasamos authProperties al SignIn
        await HttpContext.SignInAsync("MiCookieAuth", principal, authProperties);

        // Guardamos en sesión
        HttpContext.Session.SetString("Usuario", user.UsuarioNombre);
        HttpContext.Session.SetString("NombreyApellido", user.NombreyApellido);
        HttpContext.Session.SetString("Rol", user.Rol);
        HttpContext.Session.SetString("FotoPerfil", user.FotoPerfil ?? "/imagenes/usuarios/default.png");

        // IMPORTANTE: Asegúrate que la acción sea "Aplicacion" con A mayúscula si así está en CetController
        return RedirectToAction("Aplicacion", "Cet"); 
    }

    ViewBag.Error = "Acceso denegado. Verifique sus credenciales.";
    return View("Index");
}
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MiCookieAuth");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}