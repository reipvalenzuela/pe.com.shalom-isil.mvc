using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ShalomIsilWEB.Helpers
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AutorizarPantallaAttribute : ActionFilterAttribute
    {
        private readonly string _pantalla;
        private readonly string[] _rolesPermitidos;

        public AutorizarPantallaAttribute(string pantalla, params string[] rolesPermitidos)
        {
            _pantalla = pantalla;
            _rolesPermitidos = rolesPermitidos ?? Array.Empty<string>();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            var session = httpContext.Session;

            httpContext.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
            httpContext.Response.Headers["Pragma"] = "no-cache";
            httpContext.Response.Headers["Expires"] = "0";

            var idEmpleado = session.GetInt32("id_empleado");
            var usuario = session.GetString("usuemp");
            var rol = session.GetString("rol");

            if (idEmpleado == null || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(rol))
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            if (_rolesPermitidos.Length > 0 &&
                !_rolesPermitidos.Any(r => string.Equals(r, rol, StringComparison.OrdinalIgnoreCase)))
            {
                context.Result = new RedirectToActionResult("Index", "Menu", null);
                return;
            }

            if (!PermisosHelper.TienePantalla(session, _pantalla))
            {
                context.Result = new RedirectToActionResult("Index", "Menu", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}