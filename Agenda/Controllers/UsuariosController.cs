using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Agenda.Services;
using Agenda.Filters;
using Agenda.Models.ViewModels;

namespace Agenda.Controllers
{
    /// <summary>
    /// Controlador para gestión de usuarios (solo administradores)
    /// </summary>
    [RequireAdmin] // Solo administradores pueden acceder
    public class UsuariosController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        /// <summary>
        /// Muestra la lista de todos los usuarios
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<Models.Usuario> usuarios;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                usuarios = await _usuarioService.SearchUsuariosAsync(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else
            {
                usuarios = await _usuarioService.GetAllUsuariosAsync();
            }

            // Estadísticas generales
            ViewBag.TotalUsuarios = await _usuarioService.GetTotalUsuariosAsync();
            ViewBag.UsuariosActivos = await _usuarioService.GetUsuariosActivosAsync();
            ViewBag.UsuariosPorRol = await _usuarioService.GetUsuariosPorRolAsync();

            return View(usuarios);
        }

        /// <summary>
        /// Muestra los detalles de un usuario específico
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var usuario = await _usuarioService.GetUsuarioByIdAsync(id);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado";
                return RedirectToAction("Index");
            }

            // Obtener estadísticas del usuario
            ViewBag.Estadisticas = await _usuarioService.GetEstadisticasUsuarioAsync(id);

            return View(usuario);
        }

        /// <summary>
        /// Activa o desactiva un usuario
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "No autorizado" });
            }

            // No permitir desactivar el propio usuario
            if (id == userId.Value)
            {
                return Json(new { success = false, message = "No puedes desactivar tu propia cuenta" });
            }

            var resultado = await _usuarioService.ToggleUsuarioActivoAsync(id);

            if (resultado)
            {
                return Json(new { success = true, message = "Estado actualizado correctamente" });
            }

            return Json(new { success = false, message = "Error al actualizar el estado" });
        }

        /// <summary>
        /// Filtra usuarios por rol
        /// </summary>
        public async Task<IActionResult> PorRol(int rolId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var usuarios = await _usuarioService.GetUsuariosByRolAsync(rolId);

            ViewBag.TotalUsuarios = await _usuarioService.GetTotalUsuariosAsync();
            ViewBag.UsuariosActivos = await _usuarioService.GetUsuariosActivosAsync();
            ViewBag.UsuariosPorRol = await _usuarioService.GetUsuariosPorRolAsync();
            ViewBag.FiltroActivo = rolId == 1 ? "Administradores" : "Usuarios";

            return View("Index", usuarios);
        }

        /// <summary>
        /// Muestra el formulario para editar un usuario
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var usuario = await _usuarioService.GetUsuarioByIdAsync(id);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado";
                return RedirectToAction("Index");
            }

            // Crear ViewModel
            var viewModel = new EditUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email,
                Username = usuario.Username,
                Telefono = usuario.Telefono,
                IdRol = usuario.IdRol,
                Activo = usuario.Activo,
                FechaRegistro = usuario.FechaRegistro,
                UltimoAcceso = usuario.UltimoAcceso,
                NombreRol = usuario.Rol?.NombreRol
            };

            // Cargar roles
            ViewBag.Roles = new SelectList(await _usuarioService.GetRolesAsync(), "IdRol", "NombreRol", usuario.IdRol);

            return View(viewModel);
        }

        /// <summary>
        /// Procesa la edición de un usuario
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditUsuarioViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != model.IdUsuario)
            {
                TempData["Error"] = "ID de usuario no válido";
                return RedirectToAction("Index");
            }

            // Validar que no esté cambiando su propio rol si es el último admin
            if (id == userId.Value && model.IdRol != 1)
            {
                var totalAdmins = await _usuarioService.GetUsuariosByRolAsync(1);
                if (totalAdmins.Count <= 1)
                {
                    ModelState.AddModelError("IdRol", "No puedes cambiar tu rol porque eres el último administrador");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(await _usuarioService.GetRolesAsync(), "IdRol", "NombreRol", model.IdRol);
                return View(model);
            }

            var resultado = await _usuarioService.UpdateUsuarioAsync(
                model.IdUsuario,
                model.NombreCompleto,
                model.Email,
                model.Username,
                model.Telefono,
                model.IdRol,
                model.Activo,
                model.NuevaPassword
            );

            if (!resultado)
            {
                TempData["Error"] = "Error al actualizar el usuario. Verifica que el email y username no estén en uso.";
                ViewBag.Roles = new SelectList(await _usuarioService.GetRolesAsync(), "IdRol", "NombreRol", model.IdRol);
                return View(model);
            }

            TempData["Success"] = "Usuario actualizado exitosamente";
            return RedirectToAction("Details", new { id = model.IdUsuario });
        }

        /// <summary>
        /// Muestra la confirmación para eliminar un usuario
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // No permitir eliminar la propia cuenta
            if (id == userId.Value)
            {
                TempData["Error"] = "No puedes eliminar tu propia cuenta";
                return RedirectToAction("Index");
            }

            var usuario = await _usuarioService.GetUsuarioByIdAsync(id);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado";
                return RedirectToAction("Index");
            }

            // Verificar si es el último administrador
            if (usuario.IdRol == 1)
            {
                var totalAdmins = await _usuarioService.GetUsuariosByRolAsync(1);
                if (totalAdmins.Count(u => u.Activo) <= 1)
                {
                    TempData["Error"] = "No se puede eliminar el último administrador activo del sistema";
                    return RedirectToAction("Index");
                }
            }

            return View(usuario);
        }

        /// <summary>
        /// Procesa la eliminación de un usuario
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

            // No permitir eliminar la propia cuenta
            if (id == userId.Value)
            {
                TempData["Error"] = "No puedes eliminar tu propia cuenta";
                return RedirectToAction("Index");
            }

            var resultado = await _usuarioService.DeleteUsuarioAsync(id);

            if (!resultado)
            {
                TempData["Error"] = "Error al eliminar el usuario. Verifica que no sea el último administrador.";
                return RedirectToAction("Delete", new { id });
            }

            TempData["Success"] = "Usuario eliminado exitosamente";
            return RedirectToAction("Index");
        }
    }
}
