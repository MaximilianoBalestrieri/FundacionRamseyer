using Microsoft.EntityFrameworkCore;
using FundacionRamseyer.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 1. AGREGAR SERVICIOS AL CONTENEDOR
builder.Services.AddControllersWithViews();

// 2. CONFIGURAR LA BASE DE DATOS
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ConexionDB>(options =>
    options.UseSqlServer(connectionString));

// 3. CONFIGURAR AUTENTICACIÓN POR COOKIES (Ajustado para Somee)
builder.Services.AddAuthentication("MiCookieAuth")
    .AddCookie("MiCookieAuth", config =>
    {
        config.Cookie.Name = "FundacionAuthCookie"; // Nombre de la cookie física
        config.LoginPath = "/Login/Index";         // Ruta al formulario de login
        config.AccessDeniedPath = "/Login/AccesoDenegado";
        
        // Ajustes de seguridad para servidores sin HTTPS (común en planes free)
        config.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        config.Cookie.SameSite = SameSiteMode.Lax;
        config.Cookie.HttpOnly = true;
        config.ExpireTimeSpan = TimeSpan.FromHours(8);
        config.SlidingExpiration = true; // Renueva el tiempo si el usuario está activo
    });

// 4. CONFIGURAR SESIONES
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Obligatorio para que funcione la sesión
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// 5. CONFIGURAR EL PIPELINE (EL ORDEN ES VITAL)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- EL "SÁNDWICH" DE SEGURIDAD ---
app.UseSession();        // 1. Inicia la sesión
app.UseAuthentication(); // 2. Lee la cookie y reconoce al usuario
app.UseAuthorization();  // 3. Revisa si tiene permiso ([Authorize])
// ----------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();