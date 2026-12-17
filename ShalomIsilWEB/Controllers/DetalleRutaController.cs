using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class DetalleRutaController : Controller
    {
        private readonly ApplicationDbContext db;

        public DetalleRutaController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(DetalleRuta? detalle = null)
        {
            var rutas = db.ruta
                .Include(r => r.AgenciaOrigen)
                .Include(r => r.AgenciaDestino)
                .OrderByDescending(r => r.id_ruta)
                .Select(r => new
                {
                    r.id_ruta,
                    Texto = $"Ruta #{r.id_ruta}: {r.AgenciaOrigen!.nombre} -> {r.AgenciaDestino!.nombre} ({r.estado})"
                })
                .ToList();

            ViewBag.id_ruta = new SelectList(rutas, "id_ruta", "Texto", detalle?.id_ruta);

            var paquetes = db.paquete
                .Include(p => p.Envio)
                .Include(p => p.CategoriaPaquete)
                .OrderByDescending(p => p.id_paquete)
                .Select(p => new
                {
                    p.id_paquete,
                    Texto = $"Paquete #{p.id_paquete} | Envío {p.Envio!.codigo} | {p.CategoriaPaquete!.nombre} ({p.peso_kg} kg)"
                })
                .ToList();

            ViewBag.id_paquete = new SelectList(paquetes, "id_paquete", "Texto", detalle?.id_paquete);
        }

        // GET: DetalleRutaController
        public IActionResult Index()
        {
            var lista = db.detalle_ruta
                .Include(d => d.Ruta)
                    .ThenInclude(r => r!.AgenciaOrigen)
                .Include(d => d.Ruta)
                    .ThenInclude(r => r!.AgenciaDestino)
                .Include(d => d.Paquete)
                    .ThenInclude(p => p!.Envio)
                .Include(d => d.Paquete)
                    .ThenInclude(p => p!.CategoriaPaquete)
                .OrderByDescending(d => d.id_detalle)
                .ToList();

            return View(lista);
        }

        // GET: DetalleRutaController/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // GET: DetalleRutaController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var detalle = db.detalle_ruta.Find(id);
            if (detalle == null) return NotFound();

            CargarCombos(detalle);
            return View(detalle);
        }

        // GET: DetalleRutaController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var detalle = db.detalle_ruta
                .Include(d => d.Ruta)
                    .ThenInclude(r => r!.AgenciaOrigen)
                .Include(d => d.Ruta)
                    .ThenInclude(r => r!.AgenciaDestino)
                .Include(d => d.Paquete)
                    .ThenInclude(p => p!.Envio)
                .Include(d => d.Paquete)
                    .ThenInclude(p => p!.CategoriaPaquete)
                .FirstOrDefault(d => d.id_detalle == id);

            if (detalle == null) return NotFound();
            return View(detalle);
        }

        // GET: DetalleRutaController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var detalle = db.detalle_ruta
                .Include(d => d.Ruta)
                .Include(d => d.Paquete)
                    .ThenInclude(p => p!.Envio)
                .FirstOrDefault(d => d.id_detalle == id);

            if (detalle == null) return NotFound();
            return View(detalle);
        }

        // POST: DetalleRutaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_ruta,id_paquete")] DetalleRuta obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.detalle_ruta.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Paquete asignado a la ruta correctamente.";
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

        // POST: DetalleRutaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_detalle,id_ruta,id_paquete")] DetalleRuta obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_detalle;
                var detalleDb = db.detalle_ruta.Find(idBuscar);

                if (detalleDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    detalleDb.id_ruta = obj.id_ruta;
                    detalleDb.id_paquete = obj.id_paquete;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Asignación de ruta actualizada correctamente.";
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

        // POST: DetalleRutaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_detalle")] DetalleRuta obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_detalle;
                var detalle = db.detalle_ruta.Find(idBuscar);
                if (detalle != null)
                {
                    db.detalle_ruta.Remove(detalle);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El paquete fue retirado de la ruta.";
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