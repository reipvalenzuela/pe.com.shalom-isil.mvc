using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class SexoController : Controller
    {
        private readonly ApplicationDbContext db;

        public SexoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: SexoController
        public IActionResult Index()
        {
            return View(db.sexo.ToList());
        }

        // GET: SexoController/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: SexoController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var sexo = db.sexo.Find(id);
            if (sexo == null) return NotFound();
            return View(sexo);
        }

        // GET: SexoController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var sexo = db.sexo.Find(id);
            if (sexo == null) return NotFound();
            return View(sexo);
        }

        // GET: SexoController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var sexo = db.sexo.Find(id);
            if (sexo == null) return NotFound();
            return View(sexo);
        }

        // GET: SexoController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var sexo = db.sexo.Find(id);
            if (sexo == null) return NotFound();
            return View(sexo);
        }

        // POST: SexoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("descripcion")] Sexo obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    db.sexo.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Sexo registrado correctamente.";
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

        // POST: SexoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_sexo,descripcion,estado")] Sexo obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_sexo;
                var sexoDb = db.sexo.Find(idBuscar);

                if (sexoDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    sexoDb.descripcion = obj.descripcion;
                    sexoDb.estado = obj.estado;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Sexo actualizado correctamente.";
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

        // POST: SexoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_sexo")] Sexo obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_sexo;
                var sexo = db.sexo.Find(idBuscar);
                if (sexo != null)
                {
                    sexo.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El registro de sexo fue deshabilitado.";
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

        // POST: SexoController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_sexo")] Sexo obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_sexo;
                var sexo = db.sexo.Find(idBuscar);
                if (sexo != null)
                {
                    sexo.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El registro de sexo fue habilitado nuevamente.";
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