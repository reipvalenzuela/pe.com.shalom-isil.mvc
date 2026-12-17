using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class EstadoTrazabilidadController : Controller
    {
        private readonly ApplicationDbContext db;

        public EstadoTrazabilidadController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: EstadoTrazabilidad
        public IActionResult Index(string? buscar, bool? soloActivos)
        {
            try
            {
                var query = db.estado_trazabilidad.AsQueryable();

                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    string filtro = buscar.Trim().ToUpper();
                    query = query.Where(e =>
                        e.codigo.ToUpper().Contains(filtro) ||
                        e.nombre_visible.ToUpper().Contains(filtro) ||
                        (e.descripcion_defecto != null && e.descripcion_defecto.ToUpper().Contains(filtro)));
                }

                if (soloActivos == true)
                {
                    query = query.Where(e => e.estado);
                }

                ViewBag.Buscar = buscar;
                ViewBag.SoloActivos = soloActivos ?? false;

                var lista = query
                    .OrderBy(e => e.id_estado)
                    .ToList();

                return View(lista);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                TempData["Error"] = "No se pudieron cargar los estados de trazabilidad.";
                return View(new List<EstadoTrazabilidad>());
            }
        }

        // GET: EstadoTrazabilidad/Crear
        public IActionResult Crear()
        {
            var modelo = new EstadoTrazabilidad
            {
                icono = "bi-clock",
                estado = true
            };
            return View(modelo);
        }

        // POST: EstadoTrazabilidad/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(EstadoTrazabilidad modelo)
        {
            modelo.codigo = (modelo.codigo ?? string.Empty).Trim().ToUpper();
            modelo.nombre_visible = (modelo.nombre_visible ?? string.Empty).Trim();
            modelo.descripcion_defecto = string.IsNullOrWhiteSpace(modelo.descripcion_defecto)
                ? null
                : modelo.descripcion_defecto.Trim();
            modelo.icono = string.IsNullOrWhiteSpace(modelo.icono)
                ? "bi-clock"
                : modelo.icono.Trim();

            if (string.IsNullOrWhiteSpace(modelo.codigo))
            {
                ModelState.AddModelError(nameof(modelo.codigo), "El código es obligatorio.");
            }
            else if (db.estado_trazabilidad.Any(e => e.codigo.ToUpper() == modelo.codigo))
            {
                ModelState.AddModelError(nameof(modelo.codigo), "Ya existe un estado con ese código.");
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                db.estado_trazabilidad.Add(modelo);
                db.SaveChanges();
                TempData["Exito"] = "Estado de trazabilidad registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el estado.");
                return View(modelo);
            }
        }

        // GET: EstadoTrazabilidad/Editar/5
        public IActionResult Editar(int id)
        {
            var estado = db.estado_trazabilidad.Find(id);
            if (estado == null)
            {
                TempData["Error"] = "El estado solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(estado);
        }

        // POST: EstadoTrazabilidad/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, EstadoTrazabilidad modelo)
        {
            if (id != modelo.id_estado)
            {
                return BadRequest();
            }

            modelo.codigo = (modelo.codigo ?? string.Empty).Trim().ToUpper();
            modelo.nombre_visible = (modelo.nombre_visible ?? string.Empty).Trim();
            modelo.descripcion_defecto = string.IsNullOrWhiteSpace(modelo.descripcion_defecto)
                ? null
                : modelo.descripcion_defecto.Trim();
            modelo.icono = string.IsNullOrWhiteSpace(modelo.icono)
                ? "bi-clock"
                : modelo.icono.Trim();

            if (string.IsNullOrWhiteSpace(modelo.codigo))
            {
                ModelState.AddModelError(nameof(modelo.codigo), "El código es obligatorio.");
            }
            else if (db.estado_trazabilidad.Any(e => e.codigo.ToUpper() == modelo.codigo && e.id_estado != modelo.id_estado))
            {
                ModelState.AddModelError(nameof(modelo.codigo), "Ya existe otro estado con ese código.");
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                var existente = db.estado_trazabilidad.Find(id);
                if (existente == null)
                {
                    TempData["Error"] = "El estado ya no existe.";
                    return RedirectToAction(nameof(Index));
                }

                existente.codigo = modelo.codigo;
                existente.nombre_visible = modelo.nombre_visible;
                existente.descripcion_defecto = modelo.descripcion_defecto;
                existente.icono = modelo.icono;
                existente.estado = modelo.estado;

                db.SaveChanges();
                TempData["Exito"] = "Estado de trazabilidad actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el estado.");
                return View(modelo);
            }
        }

        // POST: EstadoTrazabilidad/CambiarEstado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id)
        {
            try
            {
                var existente = db.estado_trazabilidad.Find(id);
                if (existente == null)
                {
                    TempData["Error"] = "El estado no existe.";
                    return RedirectToAction(nameof(Index));
                }

                existente.estado = !existente.estado;
                db.SaveChanges();

                TempData["Exito"] = existente.estado
                    ? $"Estado \"{existente.nombre_visible}\" activado."
                    : $"Estado \"{existente.nombre_visible}\" desactivado.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                TempData["Error"] = "No se pudo cambiar el estado del registro.";
            }

            return RedirectToAction(nameof(Index));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}