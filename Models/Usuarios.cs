using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace FundacionRamseyer.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        // El '= null!;' elimina las advertencias CS8618
        public string UsuarioNombre { get; set; } = null!;
        public string Contraseña { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public string NombreyApellido { get; set; } = null!;

        // El '?' significa que este campo SÍ puede ser nulo en la BD
        public string? FotoPerfil { get; set; }

        [NotMapped]
        public IFormFile? FotoSubida { get; set; }
    }
}