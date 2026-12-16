using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class RutaController : Controller
    {
        private readonly ApplicationDbContext db;

        public RutaController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Ruta? ruta = null)
        {
            var agencias = db.agencia
                .Where(a => a.estado == true)
                .OrderBy(a => a.nombre)
                .Select(a => new
                {
                    a.id_agencia,
                    Texto = $"{a.codigo_agencia} - {a.nombre}"
                })
                .ToList();

            ViewBag.id_agencia_origen = new SelectList(agencias, "id_agencia", "Texto", ruta?.id_agencia_origen);
            ViewBag.id_agencia_destino = new SelectList(agencias, "id_agencia", "Texto", ruta?.id_agencia_destino);
        }

        // GET: RutaController
        public IActionResult Index()
        {
            var lista = db.ruta
                .Include(r => r.AgenciaOrigen)
                .Include(r => r.AgenciaDestino)
                .OrderByDescending(r => r.id_ruta)
                .ToList();

            return View(lista);
        }

        // GET: RutaController/Create
        public IActionResult Create()
        {
            var modeloInicial = new Ruta
            {
                estado = "PROGRAMADA",
                fecha_salida = DateTime.Now
            };
            CargarCombos(modeloInicial);
            return View(modeloInicial);
        }

        // GET: RutaController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var ruta = db.ruta.Find(id);
            if (ruta == null) return NotFound();

            CargarCombos(ruta);
            return View(ruta);
        }

        // GET: RutaController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var ruta = db.ruta
                .Include(r => r.AgenciaOrigen)
                .Include(r => r.AgenciaDestino)
                .FirstOrDefault(r => r.id_ruta == id);

            if (ruta == null) return NotFound();
            return View(ruta);
        }

        // GET: RutaController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var ruta = db.ruta
                .Include(r => r.AgenciaOrigen)
                .Include(r => r.AgenciaDestino)
                .FirstOrDefault(r => r.id_ruta == id);

            if (ruta == null) return NotFound();
            return View(ruta);
        }

        // POST: RutaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_agencia_origen,id_agencia_destino,fecha_salida,fecha_llegada,estado")] Ruta obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = string.IsNullOrWhiteSpace(obj.estado) ? "PROGRAMADA" : obj.estado;
                    db.ruta.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Ruta registrada correctamente.";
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

        // POST: RutaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_ruta,id_agencia_origen,id_agencia_destino,fecha_salida,fecha_llegada,estado")] Ruta obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_ruta;
                var rutaDb = db.ruta.Find(idBuscar);

                if (rutaDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    rutaDb.id_agencia_origen = obj.id_agencia_origen;
                    rutaDb.id_agencia_destino = obj.id_agencia_destino;
                    rutaDb.fecha_salida = obj.fecha_salida;
                    rutaDb.fecha_llegada = obj.fecha_llegada;
                    rutaDb.estado = obj.estado;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Ruta actualizada correctamente.";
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

        // POST: RutaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_ruta")] Ruta obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_ruta;
                var ruta = db.ruta.Find(idBuscar);
                if (ruta != null)
                {
                    ruta.estado = "CANCELADA";
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La ruta fue cancelada.";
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