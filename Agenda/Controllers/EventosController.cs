using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Agenda.Models;
using Agenda.Services;

namespace Agenda.Controllers
{
    /// <summary>
    /// Controlador para la gestión completa de eventos (CRUD)
    /// </summary>
    public class EventosController : Controller
    {
        private readonly EventoService _eventoService;

        public EventosController(EventoService eventoService)
        {
            _eventoService = eventoService;
        }

        /// <summary>
        /// Muestra la lista de eventos del usuario
        /// </summary>
        public async Task<IActionResult> Index(int? categoriaId, int? estadoId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<Evento> eventos;

            if (categoriaId.HasValue)
            {
                eventos = await _eventoService.GetEventosByCategoriaAsync(userId.Value, categoriaId.Value);
                ViewBag.FiltroActivo = "Categoría";
            }
            else if (estadoId.HasValue)
            {
                eventos = await _eventoService.GetEventosByEstadoAsync(userId.Value, estadoId.Value);
                ViewBag.FiltroActivo = "Estado";
            }
            else
            {
                eventos = await _eventoService.GetEventosByUsuarioAsync(userId.Value);
            }

            // Cargar categorías y estados para filtros
            ViewBag.Categorias = await _eventoService.GetCategoriasAsync();
            ViewBag.Estados = await _eventoService.GetEstadosEventoAsync();

            return View(eventos);
        }

        /// <summary>
        /// Muestra los detalles de un evento
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var evento = await _eventoService.GetEventoByIdAsync(id, userId.Value);

            if (evento == null)
            {
                TempData["Error"] = "Evento no encontrado";
                return RedirectToAction("Index");
            }

            return View(evento);
        }

        /// <summary>
        /// Muestra el formulario para crear un nuevo evento
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            await CargarListasDesplegablesAsync();
            return View();
        }

        /// <summary>
        /// Procesa la creación de un nuevo evento
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evento evento, int[]? tiemposRecordatorio)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // Validación personalizada de fechas
            if (evento.FechaFin < evento.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha de fin debe ser posterior a la fecha de inicio");
            }

            if (!ModelState.IsValid)
            {
                await CargarListasDesplegablesAsync();
                return View(evento);
            }

            evento.IdUsuario = userId.Value;
            var eventoCreado = await _eventoService.CreateEventoAsync(evento);

            if (eventoCreado == null)
            {
                TempData["Error"] = "Error al crear el evento. Intente nuevamente.";
                await CargarListasDesplegablesAsync();
                return View(evento);
            }

            // Crear recordatorios si se especificaron
            if (tiemposRecordatorio != null && tiemposRecordatorio.Length > 0)
            {
                foreach (var tiempo in tiemposRecordatorio)
                {
                    var recordatorio = new Recordatorio
                    {
                        IdEvento = eventoCreado.IdEvento,
                        TiempoAntes = tiempo,
                        FechaRecordatorio = eventoCreado.FechaInicio.AddMinutes(-tiempo),
                        TipoNotificacion = "Sistema",
                        Mensaje = $"Recordatorio: {eventoCreado.Titulo}"
                    };

                    await _eventoService.CreateRecordatorioAsync(recordatorio);
                }
            }

            TempData["Success"] = "Evento creado exitosamente";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Muestra el formulario para editar un evento
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var evento = await _eventoService.GetEventoByIdAsync(id, userId.Value);

            if (evento == null)
            {
                TempData["Error"] = "Evento no encontrado";
                return RedirectToAction("Index");
            }

            await CargarListasDesplegablesAsync();
            return View(evento);
        }

        /// <summary>
        /// Procesa la edición de un evento
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Evento evento)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != evento.IdEvento)
            {
                TempData["Error"] = "ID de evento no válido";
                return RedirectToAction("Index");
            }

            // Validación personalizada de fechas
            if (evento.FechaFin < evento.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha de fin debe ser posterior a la fecha de inicio");
            }

            if (!ModelState.IsValid)
            {
                await CargarListasDesplegablesAsync();
                return View(evento);
            }

            evento.IdUsuario = userId.Value;
            var resultado = await _eventoService.UpdateEventoAsync(evento);

            if (!resultado)
            {
                TempData["Error"] = "Error al actualizar el evento. Intente nuevamente.";
                await CargarListasDesplegablesAsync();
                return View(evento);
            }

            TempData["Success"] = "Evento actualizado exitosamente";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Muestra la confirmación para eliminar un evento
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var evento = await _eventoService.GetEventoByIdAsync(id, userId.Value);

            if (evento == null)
            {
                TempData["Error"] = "Evento no encontrado";
                return RedirectToAction("Index");
            }

            return View(evento);
        }

        /// <summary>
        /// Procesa la eliminación de un evento
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado = await _eventoService.DeleteEventoAsync(id, userId.Value);

            if (!resultado)
            {
                TempData["Error"] = "Error al eliminar el evento. Intente nuevamente.";
                return RedirectToAction("Index");
            }

            TempData["Success"] = "Evento eliminado exitosamente";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Cambia el estado de un evento (AJAX)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int eventoId, int estadoId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "No autorizado" });
            }

            var resultado = await _eventoService.CambiarEstadoEventoAsync(eventoId, userId.Value, estadoId);

            if (resultado)
            {
                return Json(new { success = true, message = "Estado actualizado correctamente" });
            }

            return Json(new { success = false, message = "Error al actualizar el estado" });
        }

        /// <summary>
        /// Muestra los eventos pendientes
        /// </summary>
        public async Task<IActionResult> Pendientes()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var eventos = await _eventoService.GetEventosByEstadoAsync(userId.Value, 1); // Estado Pendiente = 1
            ViewBag.Categorias = await _eventoService.GetCategoriasAsync();
            ViewBag.Estados = await _eventoService.GetEstadosEventoAsync();
            ViewBag.FiltroActivo = "Pendientes";

            return View("Index", eventos);
        }

        /// <summary>
        /// Carga las listas desplegables para categorías, estados y prioridades
        /// </summary>
        private async Task CargarListasDesplegablesAsync()
        {
            var categorias = await _eventoService.GetCategoriasAsync();
            var estados = await _eventoService.GetEstadosEventoAsync();

            ViewBag.Categorias = new SelectList(categorias, "IdCategoria", "NombreCategoria");
            ViewBag.Estados = new SelectList(estados, "IdEstado", "NombreEstado");
            ViewBag.Prioridades = new SelectList(new[] { "Alta", "Media", "Baja" });
        }
    }
}
