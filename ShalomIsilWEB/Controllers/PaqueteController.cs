using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    [AutorizarPantalla("Paquete")]
    public class PaqueteController : Controller
    {
        private readonly ApplicationDbContext db;

        public PaqueteController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Paquete? paquete = null)
        {
            var envios = db.envio
                .OrderByDescending(e => e.id_envio)
                .Select(e => new
                {
                    e.id_envio,
                    Texto = $"{e.codigo} ({e.estado})"
                })
                .ToList();

            ViewBag.id_envio = new SelectList(envios, "id_envio", "Texto", paquete?.id_envio);

            ViewBag.id_categoria = new SelectList(
                db.categoria_paquete.Where(c => c.estado == true).OrderBy(c => c.nombre).ToList(),
                "id_categoria",
                "nombre",
                paquete?.id_categoria
            );
        }

        // GET: PaqueteController
        public IActionResult Index()
        {
            var lista = db.paquete
                .Include(p => p.Envio)
                .Include(p => p.CategoriaPaquete)
                .OrderByDescending(p => p.id_paquete)
                .ToList();

            return View(lista);
        }

        // GET: PaqueteController/Create
        public IActionResult Create()
        {
            CargarCombos(new Paquete { es_fragil = false });
            return View();
        }

        // GET: PaqueteController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var paquete = db.paquete.Find(id);
            if (paquete == null) return NotFound();

            CargarCombos(paquete);
            return View(paquete);
        }

        // GET: PaqueteController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var paquete = db.paquete
                .Include(p => p.Envio)
                .Include(p => p.CategoriaPaquete)
                .FirstOrDefault(p => p.id_paquete == id);

            if (paquete == null) return NotFound();
            return View(paquete);
        }

        // GET: PaqueteController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var paquete = db.paquete
                .Include(p => p.Envio)
                .Include(p => p.CategoriaPaquete)
                .FirstOrDefault(p => p.id_paquete == id);

            if (paquete == null) return NotFound();
            return View(paquete);
        }

        // POST: PaqueteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_envio,id_categoria,peso_kg,es_fragil")] Paquete obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.paquete.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Paquete registrado correctamente.";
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

        // POST: PaqueteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_paquete,id_envio,id_categoria,peso_kg,es_fragil")] Paquete obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_paquete;
                var paqueteDb = db.paquete.Find(idBuscar);

                if (paqueteDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    paqueteDb.id_envio = obj.id_envio;
                    paqueteDb.id_categoria = obj.id_categoria;
                    paqueteDb.peso_kg = obj.peso_kg;
                    paqueteDb.es_fragil = obj.es_fragil;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Paquete actualizado correctamente.";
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

        // POST: PaqueteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_paquete")] Paquete obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_paquete;
                var paquete = db.paquete.Find(idBuscar);
                if (paquete != null)
                {
                    db.paquete.Remove(paquete);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El paquete fue eliminado correctamente.";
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