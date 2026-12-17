using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class TipoDocumentoController : Controller
    {
        private readonly ApplicationDbContext db;

        public TipoDocumentoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: TipoDocumentoController
        public IActionResult Index()
        {
            return View(db.tipo_documento.ToList());
        }

        // GET: TipoDocumentoController/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: TipoDocumentoController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var tipoDocumento = db.tipo_documento.Find(id);
            if (tipoDocumento == null) return NotFound();
            return View(tipoDocumento);
        }

        // GET: TipoDocumentoController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var tipoDocumento = db.tipo_documento.Find(id);
            if (tipoDocumento == null) return NotFound();
            return View(tipoDocumento);
        }

        // GET: TipoDocumentoController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var tipoDocumento = db.tipo_documento.Find(id);
            if (tipoDocumento == null) return NotFound();
            return View(tipoDocumento);
        }

        // GET: TipoDocumentoController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var tipoDocumento = db.tipo_documento.Find(id);
            if (tipoDocumento == null) return NotFound();
            return View(tipoDocumento);
        }

        // POST: TipoDocumentoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("descripcion")] TipoDocumento obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    db.tipo_documento.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Tipo de documento registrado correctamente.";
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

        // POST: TipoDocumentoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_tipo_documento,descripcion,estado")] TipoDocumento obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_tipo_documento;
                var tipoDocumentoDb = db.tipo_documento.Find(idBuscar);

                if (tipoDocumentoDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    tipoDocumentoDb.descripcion = obj.descripcion;
                    tipoDocumentoDb.estado = obj.estado;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Tipo de documento actualizado correctamente.";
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

        // POST: TipoDocumentoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_tipo_documento")] TipoDocumento obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_tipo_documento;
                var tipoDocumento = db.tipo_documento.Find(idBuscar);
                if (tipoDocumento != null)
                {
                    tipoDocumento.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El tipo de documento fue deshabilitado.";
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

        // POST: TipoDocumentoController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_tipo_documento")] TipoDocumento obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_tipo_documento;
                var tipoDocumento = db.tipo_documento.Find(idBuscar);
                if (tipoDocumento != null)
                {
                    tipoDocumento.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El tipo de documento fue habilitado nuevamente.";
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