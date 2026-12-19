using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext db;

        public LoginController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: Login
        public IActionResult Index()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string txtUsu, string txtCla)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsu) || string.IsNullOrWhiteSpace(txtCla))
                {
                    ViewBag.UsuarioIngresado = txtUsu;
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

                    var pantallasRol = db.rol_pantalla
                        .Include(rp => rp.Pantalla)
                        .Where(rp => rp.id_rol == empleado.id_rol
                                  && rp.activo
                                  && rp.Pantalla != null
                                  && rp.Pantalla.estado)
                        .Select(rp => rp.Pantalla!.clave)
                        .ToList();

                    PermisosHelper.GuardarPantallasEnSesion(HttpContext.Session, pantallasRol);

                    return RedirectToAction("Index", "Menu");
                }

                ViewBag.UsuarioIngresado = txtUsu;
                ViewBag.mensaje = "Usuario o clave incorrecta";
                return View();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ViewBag.UsuarioIngresado = txtUsu;
                ViewBag.mensaje = "Ocurrió un error al intentar iniciar sesión.";
                return View();
            }
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete(".AspNetCore.Session");
            return RedirectToAction("Index", "Rastreo");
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