using Microsoft.EntityFrameworkCore;
using Agenda.Data;
using Agenda.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
// Agregar servicios de Razor Pages
builder.Services.AddRazorPages();
// Configurar DbContext con SQL Server
builder.Services.AddDbContext<AgendaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar servicios de lógica de negocio
builder.Services.AddScoped<PasswordHashService>(); // Servicio de hash de contraseñas
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ContactoService>();
builder.Services.AddScoped<EventoService>();
builder.Services.AddScoped<UsuarioService>(); // Nuevo servicio para administradores

// Configurar sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración de sesión
    options.Cookie.HttpOnly = true; // Mayor seguridad
    options.Cookie.IsEssential = true; // Necesario para GDPR
});

// Agregar servicios de autenticación y autorización
builder.Services.AddHttpContextAccessor();

// Configurar las opciones de vista para buscar en Pages
builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Clear();
    options.ViewLocationFormats.Add("/Pages/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Pages/Shared/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
});

var app = builder.Build();

// =============================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// =============================================

// Configurar manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// IMPORTANTE: Session debe ir antes de Authorization
app.UseSession();

app.UseAuthorization();

// Configurar rutas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

// Configurar Razor Pages (deshabilitamos la página de inicio por defecto)
app.MapRazorPages();

// Ruta raíz: redirige a Login si no está autenticado, o al Dashboard si está autenticado
app.MapGet("/", (HttpContext context) =>
{
    var userId = context.Session.GetInt32("UserId");
    
    if (userId != null)
    {
        // Si está autenticado, redirigir al Dashboard
        return Results.Redirect("/Dashboard/Index");
    }
    else
    {
        // Si no está autenticado, redirigir al Login
        return Results.Redirect("/Auth/Login");
    }
});

app.Run();
