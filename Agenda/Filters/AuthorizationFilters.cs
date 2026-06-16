using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Agenda.Filters
{
    /// <summary>
    /// Filtro de autorización para verificar que el usuario esté autenticado
    /// Se puede aplicar a controladores o acciones específicas
    /// </summary>
    public class AuthorizeSessionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                // Si no está autenticado, redirigir al login
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }

            base.OnActionExecuting(context);
        }
    }

    /// <summary>
    /// Filtro para verificar que el usuario tenga rol de Administrador
    /// </summary>
    public class RequireAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");
            var rolId = context.HttpContext.Session.GetInt32("RolId");

            if (userId == null || rolId != 1) // 1 = Administrador
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
