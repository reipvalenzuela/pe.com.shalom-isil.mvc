using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class LogAuditoriaController : Controller
    {
        private readonly ApplicationDbContext db;

        public LogAuditoriaController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(LogAuditoria? log = null)
        {
            var empleados = db.empleado
                .OrderBy(e => e.nombres)
                .Select(e => new
                {
                    e.id_empleado,
                    Texto = $"{e.nombres} {e.apellidos}".Trim()
                })
                .ToList();

            ViewBag.id_empleado = new SelectList(empleados, "id_empleado", "Texto", log?.id_empleado);

            var clientes = db.cliente
                .OrderBy(c => c.nombres_razon_social)
                .Select(c => new
                {
                    c.id_cliente,
                    Texto = $"{c.numero_documento} - {c.nombres_razon_social}"
                })
                .ToList();

            ViewBag.id_cliente = new SelectList(clientes, "id_cliente", "Texto", log?.id_cliente);
        }

        // GET: LogAuditoriaController
        public IActionResult Index()
        {
            var lista = db.log_auditoria
                .Include(l => l.Empleado)
                .Include(l => l.Cliente)
                .OrderByDescending(l => l.id_log)
                .ToList();

            return View(lista);
        }

        // GET: LogAuditoriaController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var log = db.log_auditoria
                .Include(l => l.Empleado)
                .Include(l => l.Cliente)
                .FirstOrDefault(l => l.id_log == id);

            if (log == null) return NotFound();
            return View(log);
        }

        // GET: LogAuditoriaController/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // POST: LogAuditoriaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_empleado,id_cliente,accion,tabla_afectada,id_registro_afectado,detalle")] LogAuditoria obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.ip_origen = HttpContext.Connection.RemoteIpAddress?.ToString();
                    obj.fecha_hora = DateTime.Now;
                    db.log_auditoria.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Log de auditoría registrado correctamente.";
                    return RedirectToAction("Index");
                }

                CargarCombos(obj);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj);
                return View(obj);
            }
        }

        // GET: LogAuditoriaController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var log = db.log_auditoria
                .Include(l => l.Empleado)
                .Include(l => l.Cliente)
                .FirstOrDefault(l => l.id_log == id);

            if (log == null) return NotFound();
            return View(log);
        }

        // POST: LogAuditoriaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_log")] LogAuditoria obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_log;
                var log = db.log_auditoria.Find(idBuscar);
                if (log != null)
                {
                    db.log_auditoria.Remove(log);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El registro de log fue eliminado.";
                    return RedirectToAction("Index");
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return View(obj);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}