using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;

namespace ShalomIsilWEB.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetString("usuemp");
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return RedirectToAction("Index", "Login");
            }

            if (!PermisosHelper.TienePantalla(HttpContext.Session, "Menu"))
            {
                TempData["MensajeAdvertencia"] = "Tu perfil no tiene habilitado el acceso al panel principal.";
                return RedirectToAction("Index", "Login");
            }

            ViewBag.IdEmpleado = HttpContext.Session.GetInt32("id_empleado");
            ViewBag.Usuario = usuario;
            ViewBag.Empleado = HttpContext.Session.GetString("empleado") ?? usuario;
            ViewBag.Rol = HttpContext.Session.GetString("rol") ?? "Operador";
            ViewBag.IdAgencia = HttpContext.Session.GetInt32("id_agencia");
            ViewBag.Agencia = HttpContext.Session.GetString("agencia") ?? string.Empty;

            return View();
        }
    }
}