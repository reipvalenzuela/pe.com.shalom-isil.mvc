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

        // GET: HistorialTrazabilidad?idEnvio=1
        public IActionResult Index(int? idEnvio)
        {
            try
            {
                var query = db.historial_trazabilidad
                    .Include(h => h.Envio)
                    .Include(h => h.EstadoTrazabilidad)
                    .Include(h => h.Agencia)
                    .Include(h => h.Empleado)
                    .AsQueryable();

                if (idEnvio.HasValue && idEnvio.Value > 0)
                {
                    query = query.Where(h => h.id_envio == idEnvio.Value);
                }

                ViewBag.IdEnvioFiltro = idEnvio;
                ViewBag.EnviosFiltro = new SelectList(
                    db.envio.OrderByDescending(e => e.id_envio).ToList(),
                    "id_envio",
                    "codigo",
                    idEnvio);

                var lista = query
                    .OrderByDescending(h => h.fecha_hora)
                    .ThenByDescending(h => h.id_trazabilidad)
                    .ToList();

                return View(lista);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                TempData["Error"] = "No se pudo cargar el historial de trazabilidad.";
                return View(new List<HistorialTrazabilidad>());
            }
        }

        // GET: HistorialTrazabilidad/Crear?idEnvio=1
        public IActionResult Crear(int? idEnvio)
        {
            CargarCombos(idEnvio: idEnvio, soloEstadosActivos: true);

            var modelo = new HistorialTrazabilidad
            {
                id_envio = idEnvio ?? 0,
                fecha_hora = DateTime.Now
            };

            return View(modelo);
        }

        // POST: HistorialTrazabilidad/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(HistorialTrazabilidad modelo)
        {
            var estadoCatalogo = db.estado_trazabilidad
                .FirstOrDefault(e => e.id_estado == modelo.id_estado && e.estado);

            if (estadoCatalogo == null)
            {
                ModelState.AddModelError(nameof(modelo.id_estado), "Selecciona un estado activo del catálogo.");
            }
            else if (string.IsNullOrWhiteSpace(modelo.comentario) && !string.IsNullOrWhiteSpace(estadoCatalogo.descripcion_defecto))
            {
                modelo.comentario = estadoCatalogo.descripcion_defecto;
            }

            if (modelo.fecha_hora == default)
            {
                modelo.fecha_hora = DateTime.Now;
            }

            if (!ModelState.IsValid)
            {
                CargarCombos(
                    idEnvio: modelo.id_envio,
                    idAgencia: modelo.id_agencia,
                    idEmpleado: modelo.id_empleado,
                    idEstado: modelo.id_estado,
                    soloEstadosActivos: true);
                return View(modelo);
            }

            try
            {
                db.historial_trazabilidad.Add(modelo);
                db.SaveChanges();

                SincronizarEstadoEnvio(modelo.id_envio);

                TempData["Exito"] = "Evento de trazabilidad registrado correctamente.";
                return RedirectToAction(nameof(Index), new { idEnvio = modelo.id_envio });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError(string.Empty, "Ocurrió un error al registrar la trazabilidad.");
                CargarCombos(
                    idEnvio: modelo.id_envio,
                    idAgencia: modelo.id_agencia,
                    idEmpleado: modelo.id_empleado,
                    idEstado: modelo.id_estado,
                    soloEstadosActivos: true);
                return View(modelo);
            }
        }

        // GET: HistorialTrazabilidad/Editar/5
        public IActionResult Editar(int id)
        {
            var registro = db.historial_trazabilidad.Find(id);
            if (registro == null)
            {
                TempData["Error"] = "El registro de trazabilidad no existe.";
                return RedirectToAction(nameof(Index));
            }

            CargarCombos(
                idEnvio: registro.id_envio,
                idAgencia: registro.id_agencia,
                idEmpleado: registro.id_empleado,
                idEstado: registro.id_estado,
                soloEstadosActivos: false);

            return View(registro);
        }

        // POST: HistorialTrazabilidad/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, HistorialTrazabilidad modelo)
        {
            if (id != modelo.id_trazabilidad)
            {
                return BadRequest();
            }

            var estadoCatalogo = db.estado_trazabilidad
                .FirstOrDefault(e => e.id_estado == modelo.id_estado);

            if (estadoCatalogo == null)
            {
                ModelState.AddModelError(nameof(modelo.id_estado), "Selecciona un estado válido del catálogo.");
            }

            if (!ModelState.IsValid)
            {
                CargarCombos(
                    idEnvio: modelo.id_envio,
                    idAgencia: modelo.id_agencia,
                    idEmpleado: modelo.id_empleado,
                    idEstado: modelo.id_estado,
                    soloEstadosActivos: false);
                return View(modelo);
            }

            try
            {
                var existente = db.historial_trazabilidad.Find(id);
                if (existente == null)
                {
                    TempData["Error"] = "El registro ya no existe.";
                    return RedirectToAction(nameof(Index));
                }

                int idEnvioAnterior = existente.id_envio;

                existente.id_envio = modelo.id_envio;
                existente.id_estado = modelo.id_estado;
                existente.id_agencia = modelo.id_agencia;
                existente.id_empleado = modelo.id_empleado;
                existente.fecha_hora = modelo.fecha_hora;
                existente.comentario = modelo.comentario;

                db.SaveChanges();

                SincronizarEstadoEnvio(existente.id_envio);
                if (idEnvioAnterior != existente.id_envio)
                {
                    SincronizarEstadoEnvio(idEnvioAnterior);
                }

                TempData["Exito"] = "Evento de trazabilidad actualizado correctamente.";
                return RedirectToAction(nameof(Index), new { idEnvio = existente.id_envio });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar la trazabilidad.");
                CargarCombos(
                    idEnvio: modelo.id_envio,
                    idAgencia: modelo.id_agencia,
                    idEmpleado: modelo.id_empleado,
                    idEstado: modelo.id_estado,
                    soloEstadosActivos: false);
                return View(modelo);
            }
        }

        // POST: HistorialTrazabilidad/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var existente = db.historial_trazabilidad.Find(id);
                if (existente == null)
                {
                    TempData["Error"] = "El registro no existe.";
                    return RedirectToAction(nameof(Index));
                }

                int idEnvio = existente.id_envio;
                db.historial_trazabilidad.Remove(existente);
                db.SaveChanges();

                SincronizarEstadoEnvio(idEnvio);

                TempData["Exito"] = "Evento de trazabilidad eliminado.";
                return RedirectToAction(nameof(Index), new { idEnvio });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                TempData["Error"] = "No se pudo eliminar el registro.";
                return RedirectToAction(nameof(Index));
            }
        }

        private void SincronizarEstadoEnvio(int idEnvio)
        {
            var envio = db.envio.Find(idEnvio);
            if (envio == null) return;

            var ultimoEvento = db.historial_trazabilidad
                .Include(h => h.EstadoTrazabilidad)
                .Where(h => h.id_envio == idEnvio)
                .OrderByDescending(h => h.fecha_hora)
                .ThenByDescending(h => h.id_trazabilidad)
                .FirstOrDefault();

            if (ultimoEvento?.EstadoTrazabilidad != null && !string.IsNullOrWhiteSpace(ultimoEvento.EstadoTrazabilidad.codigo))
            {
                envio.estado = ultimoEvento.EstadoTrazabilidad.codigo;
                db.SaveChanges();
            }
        }

        private void CargarCombos(
            int? idEnvio = null,
            int? idAgencia = null,
            int? idEmpleado = null,
            int? idEstado = null,
            bool soloEstadosActivos = true)
        {
            ViewBag.Envios = new SelectList(
                db.envio.OrderByDescending(e => e.id_envio).ToList(),
                "id_envio",
                "codigo",
                idEnvio);

            ViewBag.Agencias = new SelectList(
                db.agencia.OrderBy(a => a.nombre).ToList(),
                "id_agencia",
                "nombre",
                idAgencia);

            ViewBag.Empleados = new SelectList(
                db.empleado.OrderBy(em => em.nombres).ToList(),
                "id_empleado",
                "usuario",
                idEmpleado);

            var estadosQuery = db.estado_trazabilidad.AsQueryable();
            if (soloEstadosActivos)
            {
                estadosQuery = estadosQuery.Where(est => est.estado || est.id_estado == idEstado);
            }

            var estados = estadosQuery
                .OrderBy(est => est.id_estado)
                .Select(est => new
                {
                    est.id_estado,
                    Texto = est.nombre_visible + " (" + est.codigo + ")"
                })
                .ToList();

            ViewBag.Estados = new SelectList(estados, "id_estado", "Texto", idEstado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}