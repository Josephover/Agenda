using Microsoft.AspNetCore.Mvc;
using Agenda.Services;
using Agenda.Models.ViewModels;

namespace Agenda.Controllers
{
    /// <summary>
    /// Controlador para el Dashboard principal con estadísticas
    /// </summary>
    public class DashboardController : Controller
    {
        private readonly ContactoService _contactoService;
        private readonly EventoService _eventoService;
        private readonly UsuarioService _usuarioService;

        public DashboardController(ContactoService contactoService, EventoService eventoService, UsuarioService usuarioService)
        {
            _contactoService = contactoService;
            _eventoService = eventoService;
            _usuarioService = usuarioService;
        }

        /// <summary>
        /// Muestra el dashboard principal con estadísticas y próximos eventos
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // Verificar autenticación
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var rolName = HttpContext.Session.GetString("RolName");

            // Crear ViewModel con estadísticas
            var viewModel = new DashboardViewModel
            {
                NombreUsuario = HttpContext.Session.GetString("UserName") ?? "Usuario",
                RolUsuario = rolName ?? "Usuario",
                TotalContactos = await _contactoService.GetTotalContactosAsync(userId.Value),
                TotalEventos = await _eventoService.GetTotalEventosAsync(userId.Value),
                EventosPendientes = await _eventoService.GetEventosPendientesAsync(userId.Value),
                EventosCompletados = await _eventoService.GetEventosCompletadosAsync(userId.Value),
                RecordatoriosPendientes = await _eventoService.GetRecordatoriosPendientesAsync(userId.Value),
                EventosHoy = await _eventoService.GetEventosHoyAsync(userId.Value),
                ProximosEventos = await _eventoService.GetProximosEventosAsync(userId.Value, 7)
            };

            // Si es administrador, agregar estadísticas de usuarios
            if (rolName == "Administrador")
            {
                ViewBag.TotalUsuarios = await _usuarioService.GetTotalUsuariosAsync();
                ViewBag.UsuariosActivos = await _usuarioService.GetUsuariosActivosAsync();
                ViewBag.UltimosUsuarios = await _usuarioService.GetUltimosUsuariosAsync(5);
            }

            return View(viewModel);
        }
    }
}
