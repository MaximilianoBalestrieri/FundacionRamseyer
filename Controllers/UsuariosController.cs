using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FundacionRamseyer.Models;

namespace FundacionRamseyer.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ConexionDB db;
        private readonly IWebHostEnvironment _env;

        public UsuariosController(IWebHostEnvironment env, ConexionDB context)
        {
            _env = env;
            db = context;
        }

        // --- LISTADO DE USUARIOS ---
        public ActionResult Index(string searchString, string sortOrder)
        {
            var nombreUsuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(nombreUsuario))
                return RedirectToAction("Index", "Login");

            // Información para el Layout/Header
            var usuarioActual = db.ObtenerUsuarioPorNombre(nombreUsuario);
            if (usuarioActual == null) return RedirectToAction("Index", "Login");

            ViewBag.Usuario = usuarioActual.UsuarioNombre;
            ViewBag.FotoPerfil = usuarioActual.FotoPerfil ?? "/imagenes/usuarios/default.png";
            ViewBag.Apellido = usuarioActual.NombreyApellido;
            ViewBag.Rol = usuarioActual.Rol;

            // Lógica de búsqueda y ordenamiento
            var lista = db.ObtenerUsuarios();

            if (!string.IsNullOrEmpty(searchString))
            {
                var lowerSearch = searchString.ToLower();
                lista = lista.Where(u => u.NombreyApellido != null &&
                                         u.NombreyApellido.ToLower().Contains(lowerSearch)).ToList();
            }

            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.RolSortParm = sortOrder == "Rol" ? "rol_desc" : "Rol";

            lista = sortOrder switch
            {
                "name_desc" => lista.OrderByDescending(u => u.NombreyApellido).ToList(),
                "Rol" => lista.OrderBy(u => u.Rol).ToList(),
                "rol_desc" => lista.OrderByDescending(u => u.Rol).ToList(),
                _ => lista.OrderBy(u => u.NombreyApellido).ToList(),
            };

            return View(lista);
        }

        // --- CREAR USUARIO ---
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (!ModelState.IsValid) return View(usuario);

            if (usuario.FotoSubida != null && usuario.FotoSubida.Length > 0)
            {
                string nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(usuario.FotoSubida.FileName).ToLower();
                string rutaFotos = Path.Combine(_env.WebRootPath, "imagenes", "usuarios");
                
                if (!Directory.Exists(rutaFotos)) Directory.CreateDirectory(rutaFotos);

                string rutaCompleta = Path.Combine(rutaFotos, nombreArchivo);
                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await usuario.FotoSubida.CopyToAsync(stream);
                }
                usuario.FotoPerfil = "/imagenes/usuarios/" + nombreArchivo;
            }
            else
            {
                usuario.FotoPerfil = "/imagenes/usuarios/default.png";
            }

            db.AgregarUsuario(usuario);
            return RedirectToAction("Index");
        }

        // --- EDITAR USUARIO ---
        public IActionResult Edit(int id)
        {
            var usuario = db.ObtenerUsuarioPorId(id);
            return usuario == null ? NotFound() : View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Usuario usuario, IFormFile? FotoNueva)
        {
            // Nota: Aquí validamos solo los campos necesarios si el ModelState falla por la foto
            var usuarioOriginal = db.ObtenerUsuarioPorId(usuario.IdUsuario);
            if (usuarioOriginal == null) return NotFound();

            if (FotoNueva != null && FotoNueva.Length > 0)
            {
                string nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(FotoNueva.FileName).ToLower();
                string rutaCarpeta = Path.Combine(_env.WebRootPath, "imagenes", "usuarios");
                
                if (!Directory.Exists(rutaCarpeta)) Directory.CreateDirectory(rutaCarpeta);

                string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);
                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    FotoNueva.CopyTo(stream);
                }
                usuarioOriginal.FotoPerfil = "/imagenes/usuarios/" + nombreArchivo;
            }

            usuarioOriginal.UsuarioNombre = usuario.UsuarioNombre;
            usuarioOriginal.NombreyApellido = usuario.NombreyApellido;
            usuarioOriginal.Contraseña = usuario.Contraseña;
            usuarioOriginal.Rol = usuario.Rol;

            db.ActualizarUsuario(usuarioOriginal);
            return RedirectToAction("Index");
        }

        // --- ELIMINAR USUARIO ---
        public ActionResult Delete(int id)
        {
            var usuario = db.ObtenerUsuarioPorId(id);
            return usuario == null ? RedirectToAction("Index") : View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int idUsuario)
        {
            try
            {
                db.EliminarUsuario(idUsuario);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al eliminar: " + ex.Message;
                return View(db.ObtenerUsuarioPorId(idUsuario));
            }
        }
    }
}