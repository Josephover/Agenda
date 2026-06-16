using Microsoft.AspNetCore.Mvc;
using Agenda.Models.ViewModels;
using Agenda.Services;

namespace Agenda.Controllers
{
    /// <summary>
    /// Controlador para manejo de autenticación (Login, Register, Logout)
    /// </summary>
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        #region Login

        /// <summary>
        /// Muestra la página de inicio de sesión
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            // Si ya está autenticado, redirigir al dashboard
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }

        /// <summary>
        /// Procesa el inicio de sesión
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _authService.LoginAsync(model.Username, model.Password);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario o contraseña incorrectos";
                return View(model);
            }

            // Guardar información en la sesión
            HttpContext.Session.SetInt32("UserId", usuario.IdUsuario);
            HttpContext.Session.SetString("UserName", usuario.NombreCompleto);
            HttpContext.Session.SetString("Username", usuario.Username);
            HttpContext.Session.SetInt32("RolId", usuario.IdRol);
            HttpContext.Session.SetString("RolName", usuario.Rol?.NombreRol ?? "Usuario");

            TempData["Success"] = $"Bienvenido, {usuario.NombreCompleto}";
            return RedirectToAction("Index", "Dashboard");
        }

        #endregion

        #region Register

        /// <summary>
        /// Muestra la página de registro
        /// </summary>
        [HttpGet]
        public IActionResult Register()
        {
            // Si ya está autenticado, redirigir al dashboard
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }

        /// <summary>
        /// Procesa el registro de un nuevo usuario
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Verificar si el username ya existe
            if (await _authService.UsernameExistsAsync(model.Username))
            {
                ModelState.AddModelError("Username", "Este nombre de usuario ya está registrado");
                return View(model);
            }

            // Verificar si el email ya existe
            if (await _authService.EmailExistsAsync(model.Email))
            {
                ModelState.AddModelError("Email", "Este correo electrónico ya está registrado");
                return View(model);
            }

            var resultado = await _authService.RegisterAsync(model);

            if (!resultado)
            {
                TempData["Error"] = "Error al registrar el usuario. Intente nuevamente.";
                return View(model);
            }

            TempData["Success"] = "Registro exitoso. Ahora puede iniciar sesión.";
            return RedirectToAction("Login");
        }

        #endregion

        #region Logout

        /// <summary>
        /// Cierra la sesión del usuario
        /// </summary>
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Sesión cerrada exitosamente";
            return RedirectToAction("Login");
        }

        #endregion
    }
}
