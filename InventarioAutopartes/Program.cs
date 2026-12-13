using InventarioAutopartes.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// MVC (controladores con vistas) + Web API
builder.Services.AddControllersWithViews();

// Login con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Account/Login";
        opciones.AccessDeniedPath = "/Account/AccesoDenegado";
    });

// Token de seguridad para las peticiones AJAX (se envía en la cabecera)
builder.Services.AddAntiforgery(opciones => opciones.HeaderName = "RequestVerificationToken");

// Inyección de dependencias de los repositorios (acceso a datos)
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<ProveedorRepository>();
builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<MovimientoRepository>();
builder.Services.AddScoped<ReporteRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Punto como separador decimal (precios como 85.50)
app.UseRequestLocalization("en-US");

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
