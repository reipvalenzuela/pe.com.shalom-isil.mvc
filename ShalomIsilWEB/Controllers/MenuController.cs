using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;

namespace ShalomIsilWEB.Controllers
{
    [AutorizarPantalla("Menu")]
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetString("usuemp")!;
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