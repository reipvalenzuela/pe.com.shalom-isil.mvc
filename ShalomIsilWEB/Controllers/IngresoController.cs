using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class IngresoController : Controller
    {
        private readonly ApplicationDbContext db;

        public IngresoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: IngresoController
        public IActionResult Index()
        {
            return View();
        }

        // POST: IngresoController
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string txtUsu, string txtCla)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsu) || string.IsNullOrWhiteSpace(txtCla))
                {
                    ViewBag.mensaje = "Ingrese su usuario y contraseña.";
                    return View();
                }

                Empleado? empleado = db.empleado
                    .Include(e => e.Rol)
                    .Include(e => e.Agencia)
                    .FirstOrDefault(e => e.usuario == txtUsu && e.password_hash == txtCla && e.estado == true);

                if (empleado != null)
                {
                    HttpContext.Session.SetInt32("id_empleado", empleado.id_empleado);
                    HttpContext.Session.SetString("usuemp", empleado.usuario ?? string.Empty);
                    HttpContext.Session.SetString("empleado", $"{empleado.nombres} {empleado.apellidos}".Trim());
                    HttpContext.Session.SetString("rol", empleado.Rol?.descripcion ?? string.Empty);
                    HttpContext.Session.SetInt32("id_agencia", empleado.id_agencia);
                    HttpContext.Session.SetString("agencia", empleado.Agencia?.nombre ?? string.Empty);

                    return RedirectToAction("Index", "Menu");
                }

                ViewBag.mensaje = "Usuario o clave incorrecta";
                return View();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ViewBag.mensaje = "Ocurrió un error al intentar iniciar sesión.";
                return View();
            }
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}