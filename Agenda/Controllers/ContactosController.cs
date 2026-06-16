using Microsoft.AspNetCore.Mvc;
using Agenda.Models;
using Agenda.Services;

namespace Agenda.Controllers
{
    /// <summary>
    /// Controlador para la gestión completa de contactos (CRUD)
    /// </summary>
    public class ContactosController : Controller
    {
        private readonly ContactoService _contactoService;

        public ContactosController(ContactoService contactoService)
        {
            _contactoService = contactoService;
        }

        /// <summary>
        /// Muestra la lista de contactos del usuario
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<Contacto> contactos;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                contactos = await _contactoService.SearchContactosAsync(userId.Value, searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else
            {
                contactos = await _contactoService.GetContactosByUsuarioAsync(userId.Value);
            }

            return View(contactos);
        }

        /// <summary>
        /// Muestra los detalles de un contacto
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var contacto = await _contactoService.GetContactoByIdAsync(id, userId.Value);

            if (contacto == null)
            {
                TempData["Error"] = "Contacto no encontrado";
                return RedirectToAction("Index");
            }

            return View(contacto);
        }

        /// <summary>
        /// Muestra el formulario para crear un nuevo contacto
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        /// <summary>
        /// Procesa la creación de un nuevo contacto
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contacto contacto)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                return View(contacto);
            }

            contacto.IdUsuario = userId.Value;
            var resultado = await _contactoService.CreateContactoAsync(contacto);

            if (!resultado)
            {
                TempData["Error"] = "Error al crear el contacto. Intente nuevamente.";
                return View(contacto);
            }

            TempData["Success"] = "Contacto creado exitosamente";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Muestra el formulario para editar un contacto
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var contacto = await _contactoService.GetContactoByIdAsync(id, userId.Value);

            if (contacto == null)
            {
                TempData["Error"] = "Contacto no encontrado";
                return RedirectToAction("Index");
            }

            return View(contacto);
        }

        /// <summary>
        /// Procesa la edición de un contacto
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contacto contacto)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != contacto.IdContacto)
            {
                TempData["Error"] = "ID de contacto no válido";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                return View(contacto);
            }

            contacto.IdUsuario = userId.Value;
            var resultado = await _contactoService.UpdateContactoAsync(contacto);

            if (!resultado)
            {
                TempData["Error"] = "Error al actualizar el contacto. Intente nuevamente.";
                return View(contacto);
            }

            TempData["Success"] = "Contacto actualizado exitosamente";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Muestra la confirmación para eliminar un contacto
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var contacto = await _contactoService.GetContactoByIdAsync(id, userId.Value);

            if (contacto == null)
            {
                TempData["Error"] = "Contacto no encontrado";
                return RedirectToAction("Index");
            }

            return View(contacto);
        }

        /// <summary>
        /// Procesa la eliminación de un contacto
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

            var resultado = await _contactoService.DeleteContactoAsync(id, userId.Value);

            if (!resultado)
            {
                TempData["Error"] = "Error al eliminar el contacto. Intente nuevamente.";
                return RedirectToAction("Index");
            }

            TempData["Success"] = "Contacto eliminado exitosamente";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Muestra los contactos favoritos
        /// </summary>
        public async Task<IActionResult> Favoritos()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var contactos = await _contactoService.GetContactosFavoritosAsync(userId.Value);
            return View("Index", contactos);
        }
    }
}
