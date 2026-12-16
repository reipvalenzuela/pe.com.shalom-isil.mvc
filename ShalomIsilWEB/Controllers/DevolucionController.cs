using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class DevolucionController : Controller
    {
        private readonly ApplicationDbContext db;

        public DevolucionController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Devolucion? devolucion = null)
        {
            var envios = db.envio
                .OrderByDescending(e => e.id_envio)
                .Select(e => new
                {
                    e.id_envio,
                    Texto = $"{e.codigo} ({e.estado})"
                })
                .ToList();

            ViewBag.id_envio = new SelectList(envios, "id_envio", "Texto", devolucion?.id_envio);

            var agencias = db.agencia
                .Where(a => a.estado == true)
                .OrderBy(a => a.nombre)
                .Select(a => new
                {
                    a.id_agencia,
                    Texto = $"{a.codigo_agencia} - {a.nombre}"
                })
                .ToList();

            ViewBag.id_agencia_retorno = new SelectList(agencias, "id_agencia", "Texto", devolucion?.id_agencia_retorno);
        }

        // GET: DevolucionController
        public IActionResult Index()
        {
            var lista = db.devolucion
                .Include(d => d.Envio)
                .Include(d => d.AgenciaRetorno)
                .OrderByDescending(d => d.id_devolucion)
                .ToList();

            return View(lista);
        }

        // GET: DevolucionController/Create
        public IActionResult Create()
        {
            var modeloInicial = new Devolucion
            {
                estado = "SOLICITADA",
                costo_retorno = 0.00m,
                fecha_solicitud = DateTime.Now
            };
            CargarCombos(modeloInicial);
            return View(modeloInicial);
        }

        // GET: DevolucionController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var devolucion = db.devolucion.Find(id);
            if (devolucion == null) return NotFound();

            CargarCombos(devolucion);
            return View(devolucion);
        }

        // GET: DevolucionController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var devolucion = db.devolucion
                .Include(d => d.Envio)
                .Include(d => d.AgenciaRetorno)
                .FirstOrDefault(d => d.id_devolucion == id);

            if (devolucion == null) return NotFound();
            return View(devolucion);
        }

        // GET: DevolucionController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var devolucion = db.devolucion
                .Include(d => d.Envio)
                .Include(d => d.AgenciaRetorno)
                .FirstOrDefault(d => d.id_devolucion == id);

            if (devolucion == null) return NotFound();
            return View(devolucion);
        }

        // POST: DevolucionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_envio,id_agencia_retorno,motivo,costo_retorno,estado")] Devolucion obj)
        {
            try
            {
                bool yaExisteDevolucion = db.devolucion.Any(d => d.id_envio == obj.id_envio);
                if (yaExisteDevolucion)
                {
                    ModelState.AddModelError("id_envio", "Este envío ya cuenta con una devolución registrada.");
                }

                if (ModelState.IsValid)
                {
                    obj.estado = string.IsNullOrWhiteSpace(obj.estado) ? "SOLICITADA" : obj.estado;
                    obj.costo_retorno = obj.costo_retorno ?? 0.00m;
                    obj.fecha_solicitud = DateTime.Now;
                    db.devolucion.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Devolución registrada correctamente.";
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

        // POST: DevolucionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_devolucion,id_envio,id_agencia_retorno,motivo,costo_retorno,estado,fecha_cierre")] Devolucion obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_devolucion;
                var devolucionDb = db.devolucion.Find(idBuscar);

                if (devolucionDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    devolucionDb.id_envio = obj.id_envio;
                    devolucionDb.id_agencia_retorno = obj.id_agencia_retorno;
                    devolucionDb.motivo = obj.motivo;
                    devolucionDb.costo_retorno = obj.costo_retorno ?? 0.00m;
                    devolucionDb.estado = obj.estado;
                    devolucionDb.fecha_cierre = obj.fecha_cierre;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Devolución actualizada correctamente.";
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

        // POST: DevolucionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_devolucion")] Devolucion obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_devolucion;
                var devolucion = db.devolucion.Find(idBuscar);
                if (devolucion != null)
                {
                    devolucion.estado = "ANULADA";
                    devolucion.fecha_cierre = DateTime.Now;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La devolución fue anulada.";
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