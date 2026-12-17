using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class RolController : Controller
    {
        private readonly ApplicationDbContext db;

        public RolController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: RolController
        public IActionResult Index()
        {
            return View(db.rol.ToList());
        }

        // GET: RolController/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: RolController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var rol = db.rol.Find(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        // GET: RolController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var rol = db.rol.Find(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        // GET: RolController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var rol = db.rol.Find(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        // GET: RolController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var rol = db.rol.Find(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        // POST: RolController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("descripcion")] Rol obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    db.rol.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Rol registrado correctamente.";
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

        // POST: RolController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_rol,descripcion,estado")] Rol obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_rol;
                var rolDb = db.rol.Find(idBuscar);

                if (rolDb != null && ModelState.IsValid)
                {
                    rolDb.descripcion = obj.descripcion;
                    rolDb.estado = obj.estado;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Rol actualizado correctamente.";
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

        // POST: RolController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_rol")] Rol obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_rol;
                var rol = db.rol.Find(idBuscar);
                if (rol != null)
                {
                    rol.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El rol fue deshabilitado.";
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

        // POST: RolController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_rol")] Rol obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_rol;
                var rol = db.rol.Find(idBuscar);
                if (rol != null)
                {
                    rol.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El rol fue habilitado nuevamente.";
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