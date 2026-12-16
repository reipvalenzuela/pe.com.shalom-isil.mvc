using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class HistorialTrazabilidadController : Controller
    {
        private readonly ApplicationDbContext db;

        public HistorialTrazabilidadController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(HistorialTrazabilidad? historial = null)
        {
            var envios = db.envio
                .OrderByDescending(e => e.id_envio)
                .Select(e => new
                {
                    e.id_envio,
                    Texto = $"{e.codigo} ({e.estado})"
                })
                .ToList();

            ViewBag.id_envio = new SelectList(envios, "id_envio", "Texto", historial?.id_envio);

            var agencias = db.agencia
                .Where(a => a.estado == true)
                .OrderBy(a => a.nombre)
                .Select(a => new
                {
                    a.id_agencia,
                    Texto = $"{a.codigo_agencia} - {a.nombre}"
                })
                .ToList();

            ViewBag.id_agencia = new SelectList(agencias, "id_agencia", "Texto", historial?.id_agencia);

            var empleados = db.empleado
                .Where(e => e.estado == true)
                .OrderBy(e => e.nombres)
                .Select(e => new
                {
                    e.id_empleado,
                    Texto = $"{e.nombres} {e.apellidos}".Trim()
                })
                .ToList();

            ViewBag.id_empleado = new SelectList(empleados, "id_empleado", "Texto", historial?.id_empleado);
        }

        // GET: HistorialTrazabilidadController
        public IActionResult Index()
        {
            var lista = db.historial_trazabilidad
                .Include(h => h.Envio)
                .Include(h => h.Agencia)
                .Include(h => h.Empleado)
                .OrderByDescending(h => h.id_trazabilidad)
                .ToList();

            return View(lista);
        }

        // GET: HistorialTrazabilidadController/Create
        public IActionResult Create()
        {
            var modeloInicial = new HistorialTrazabilidad
            {
                id_empleado = HttpContext.Session.GetInt32("id_empleado") ?? 0,
                id_agencia = HttpContext.Session.GetInt32("id_agencia") ?? 0,
                fecha_hora = DateTime.Now
            };
            CargarCombos(modeloInicial);
            return View(modeloInicial);
        }

        // GET: HistorialTrazabilidadController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var historial = db.historial_trazabilidad.Find(id);
            if (historial == null) return NotFound();

            CargarCombos(historial);
            return View(historial);
        }

        // GET: HistorialTrazabilidadController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var historial = db.historial_trazabilidad
                .Include(h => h.Envio)
                .Include(h => h.Agencia)
                .Include(h => h.Empleado)
                .FirstOrDefault(h => h.id_trazabilidad == id);

            if (historial == null) return NotFound();
            return View(historial);
        }

        // GET: HistorialTrazabilidadController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var historial = db.historial_trazabilidad
                .Include(h => h.Envio)
                .Include(h => h.Agencia)
                .Include(h => h.Empleado)
                .FirstOrDefault(h => h.id_trazabilidad == id);

            if (historial == null) return NotFound();
            return View(historial);
        }

        // POST: HistorialTrazabilidadController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_envio,estado,id_agencia,id_empleado,comentario")] HistorialTrazabilidad obj)
        {
            try
            {
                if (obj.id_empleado == 0 && HttpContext.Session.GetInt32("id_empleado") != null)
                {
                    obj.id_empleado = HttpContext.Session.GetInt32("id_empleado")!.Value;
                }

                if (ModelState.IsValid)
                {
                    obj.fecha_hora = DateTime.Now;
                    db.historial_trazabilidad.Add(obj);

                    var envio = db.envio.Find(obj.id_envio);
                    if (envio != null && !string.IsNullOrWhiteSpace(obj.estado))
                    {
                        envio.estado = obj.estado;
                        if (obj.estado.Equals("ENTREGADO", StringComparison.OrdinalIgnoreCase) && envio.fecha_entrega == null)
                        {
                            envio.fecha_entrega = DateTime.Now;
                        }
                    }

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Evento de trazabilidad registrado correctamente.";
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

        // POST: HistorialTrazabilidadController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_trazabilidad,id_envio,estado,id_agencia,id_empleado,comentario")] HistorialTrazabilidad obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_trazabilidad;
                var historialDb = db.historial_trazabilidad.Find(idBuscar);

                if (historialDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    historialDb.id_envio = obj.id_envio;
                    historialDb.estado = obj.estado;
                    historialDb.id_agencia = obj.id_agencia;
                    historialDb.id_empleado = obj.id_empleado;
                    historialDb.comentario = obj.comentario;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Registro de trazabilidad actualizado correctamente.";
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

        // POST: HistorialTrazabilidadController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_trazabilidad")] HistorialTrazabilidad obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_trazabilidad;
                var historial = db.historial_trazabilidad.Find(idBuscar);
                if (historial != null)
                {
                    db.historial_trazabilidad.Remove(historial);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El registro de trazabilidad fue eliminado.";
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