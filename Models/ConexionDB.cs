using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using FundacionRamseyer.Models;
using Microsoft.Extensions.Configuration;

namespace FundacionRamseyer.Models
{
    public class ConexionDB : DbContext
    {
        private readonly string _connectionString;

        public ConexionDB(DbContextOptions<ConexionDB> options, IConfiguration config)
            : base(options)
        {
            _connectionString = config.GetConnectionString("DefaultConnection") ?? "";
        }

        public DbSet<Usuario> Usuarios { get; set; }

        // Helper para obtener la conexión abierta
        private SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Usuario>().HasKey(u => u.IdUsuario);
        }

        // ==========================================
        // MÉTODOS DE LOGUEO Y BÚSQUEDA
        // ==========================================

        public Usuario? BuscarUsuario(string usuarioNombre, string clave)
        {
            Usuario? usuarioEncontrado = null;
            using (SqlConnection con = ObtenerConexion())
            {
                // Usamos los nombres reales de tus columnas en SQL: usuario y contraseña
                string query = @"SELECT idUsuario, usuario, contraseña, rol, nombreyApellido, fotoPerfil 
                                 FROM Usuarios 
                                 WHERE usuario = @user AND contraseña = @pass";
                
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@user", usuarioNombre);
                    cmd.Parameters.AddWithValue("@pass", clave);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuarioEncontrado = MapearUsuario(dr);
                        }
                    }
                }
            }
            return usuarioEncontrado;
        }

        public Usuario? ObtenerUsuarioPorNombre(string nombreUsuario)
        {
            Usuario? u = null;
            using (var connection = ObtenerConexion())
            {
                var query = "SELECT idUsuario, usuario, contraseña, rol, nombreyApellido, fotoPerfil FROM Usuarios WHERE usuario = @nombre";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", nombreUsuario);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read()) u = MapearUsuario(reader);
                    }
                }
            }
            return u;
        }

        public Usuario? ObtenerUsuarioPorId(int idUsuario)
        {
            Usuario? usuario = null;
            using (var con = ObtenerConexion())
            {
                var cmd = new SqlCommand("SELECT idUsuario, usuario, contraseña, rol, nombreyApellido, fotoPerfil FROM Usuarios WHERE idUsuario = @id", con);
                cmd.Parameters.AddWithValue("@id", idUsuario);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) usuario = MapearUsuario(reader);
                }
            }
            return usuario;
        }

        // ==========================================
        // MÉTODOS CRUD (ABM)
        // ==========================================

        public List<Usuario> ObtenerUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            using (var con = ObtenerConexion())
            {
                var cmd = new SqlCommand("SELECT idUsuario, usuario, contraseña, rol, nombreyApellido, fotoPerfil FROM Usuarios", con);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(MapearUsuario(reader));
                    }
                }
            }
            return lista;
        }

        public void AgregarUsuario(Usuario u)
        {
            using (var con = ObtenerConexion())
            {
                var query = "INSERT INTO Usuarios (usuario, contraseña, rol, nombreyApellido, fotoPerfil) VALUES (@u, @p, @r, @n, @f)";
                var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", u.UsuarioNombre);
                cmd.Parameters.AddWithValue("@p", u.Contraseña);
                cmd.Parameters.AddWithValue("@r", u.Rol);
                cmd.Parameters.AddWithValue("@n", u.NombreyApellido);
                cmd.Parameters.AddWithValue("@f", (object?)u.FotoPerfil ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarUsuario(Usuario u)
        {
            using (var con = ObtenerConexion())
            {
                var query = @"UPDATE Usuarios SET usuario=@u, contraseña=@p, rol=@r, nombreyApellido=@n, fotoPerfil=@f 
                              WHERE idUsuario=@id";
                var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", u.IdUsuario);
                cmd.Parameters.AddWithValue("@u", u.UsuarioNombre);
                cmd.Parameters.AddWithValue("@p", u.Contraseña);
                cmd.Parameters.AddWithValue("@r", u.Rol);
                cmd.Parameters.AddWithValue("@n", u.NombreyApellido);
                cmd.Parameters.AddWithValue("@f", (object?)u.FotoPerfil ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarUsuario(int idUsuario)
        {
            using (var con = ObtenerConexion())
            {
                var cmd = new SqlCommand("DELETE FROM Usuarios WHERE idUsuario=@id", con);
                cmd.Parameters.AddWithValue("@id", idUsuario);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ==========================================
        // ACTUALIZACIONES ESPECÍFICAS
        // ==========================================

        public void ActualizarRutaFoto(Usuario u)
        {
            using (var connection = ObtenerConexion())
            {
                var query = "UPDATE Usuarios SET fotoPerfil = @foto WHERE idUsuario = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@foto", (object?)u.FotoPerfil ?? DBNull.Value);
                    command.Parameters.AddWithValue("@id", u.IdUsuario);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarClave(Usuario u)
        {
            using (var connection = ObtenerConexion())
            {
                var query = "UPDATE Usuarios SET contraseña = @p WHERE idUsuario = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@p", u.Contraseña);
                    command.Parameters.AddWithValue("@id", u.IdUsuario);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // MÉTODOS PRIVADOS (MAPEO)
        // ==========================================

        private Usuario MapearUsuario(SqlDataReader reader)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(reader["idUsuario"]),
                UsuarioNombre = reader["usuario"].ToString() ?? "",
                Contraseña = reader["contraseña"].ToString() ?? "",
                Rol = reader["rol"].ToString() ?? "",
                NombreyApellido = reader["nombreyApellido"].ToString() ?? "",
                // Si la foto es nula en BD, le ponemos la de por defecto
                FotoPerfil = reader["fotoPerfil"] != DBNull.Value ? reader["fotoPerfil"].ToString() : "/imagenes/usuarios/default.png"
            };
        }
    }
}