using Microsoft.AspNetCore.Mvc;

namespace ShalomIsilWEB.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("id_empleado") == null)
            {
                return RedirectToAction("Index", "Ingreso");
            }

            ViewBag.Empleado = HttpContext.Session.GetString("empleado");
            ViewBag.Rol = HttpContext.Session.GetString("rol");
            ViewBag.Agencia = HttpContext.Session.GetString("agencia");
            return View();
        }
    }
}