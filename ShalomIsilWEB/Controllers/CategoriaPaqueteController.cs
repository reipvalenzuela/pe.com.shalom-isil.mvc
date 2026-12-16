using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class CategoriaPaqueteController : Controller
    {
        private readonly ApplicationDbContext db;

        public CategoriaPaqueteController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: CategoriaPaqueteController
        public IActionResult Index()
        {
            return View(db.categoria_paquete.ToList());
        }

        // GET: CategoriaPaqueteController/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: CategoriaPaqueteController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var categoria = db.categoria_paquete.Find(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // GET: CategoriaPaqueteController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var categoria = db.categoria_paquete.Find(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // GET: CategoriaPaqueteController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var categoria = db.categoria_paquete.Find(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // GET: CategoriaPaqueteController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var categoria = db.categoria_paquete.Find(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // POST: CategoriaPaqueteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre,descripcion")] CategoriaPaquete obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    db.categoria_paquete.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Categoría de paquete registrada correctamente.";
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

        // POST: CategoriaPaqueteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_categoria,nombre,descripcion,estado")] CategoriaPaquete obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_categoria;
                var categoriaDb = db.categoria_paquete.Find(idBuscar);

                if (categoriaDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    categoriaDb.nombre = obj.nombre;
                    categoriaDb.descripcion = obj.descripcion;
                    categoriaDb.estado = obj.estado;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Categoría de paquete actualizada correctamente.";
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

        // POST: CategoriaPaqueteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_categoria")] CategoriaPaquete obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_categoria;
                var categoria = db.categoria_paquete.Find(idBuscar);
                if (categoria != null)
                {
                    categoria.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La categoría de paquete fue deshabilitada.";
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

        // POST: CategoriaPaqueteController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_categoria")] CategoriaPaquete obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_categoria;
                var categoria = db.categoria_paquete.Find(idBuscar);
                if (categoria != null)
                {
                    categoria.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La categoría de paquete fue habilitada nuevamente.";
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