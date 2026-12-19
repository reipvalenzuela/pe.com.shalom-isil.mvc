using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    [AutorizarPantalla("Cliente")]
    public class EmpleadoController : Controller
    {
        private readonly ApplicationDbContext db;

        public EmpleadoController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Empleado? empleado = null)
        {
            ViewBag.id_agencia = new SelectList(
                db.agencia.Where(a => a.estado == true).OrderBy(a => a.nombre).ToList(),
                "id_agencia",
                "nombre",
                empleado?.id_agencia
            );

            ViewBag.id_rol = new SelectList(
                db.rol.Where(r => r.estado == true).OrderBy(r => r.descripcion).ToList(),
                "id_rol",
                "descripcion",
                empleado?.id_rol
            );

            ViewBag.id_tipo_documento = new SelectList(
                db.tipo_documento.Where(t => t.estado == true).OrderBy(t => t.descripcion).ToList(),
                "id_tipo_documento",
                "descripcion",
                empleado?.id_tipo_documento
            );

            ViewBag.id_sexo = new SelectList(
                db.sexo.Where(s => s.estado == true).OrderBy(s => s.descripcion).ToList(),
                "id_sexo",
                "descripcion",
                empleado?.id_sexo
            );
        }

        // GET: EmpleadoController
        public IActionResult Index()
        {
            var lista = db.empleado
                .Include(e => e.Agencia)
                .Include(e => e.Rol)
                .Include(e => e.TipoDocumento)
                .Include(e => e.Sexo)
                .ToList();
            return View(lista);
        }

        // GET: EmpleadoController/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // GET: EmpleadoController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var empleado = db.empleado.Find(id);
            if (empleado == null) return NotFound();

            CargarCombos(empleado);
            return View(empleado);
        }

        // GET: EmpleadoController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var empleado = db.empleado
                .Include(e => e.Agencia)
                .Include(e => e.Rol)
                .Include(e => e.TipoDocumento)
                .Include(e => e.Sexo)
                .FirstOrDefault(e => e.id_empleado == id);

            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // GET: EmpleadoController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var empleado = db.empleado
                .Include(e => e.Agencia)
                .Include(e => e.Rol)
                .Include(e => e.TipoDocumento)
                .Include(e => e.Sexo)
                .FirstOrDefault(e => e.id_empleado == id);

            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // GET: EmpleadoController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var empleado = db.empleado
                .Include(e => e.Agencia)
                .Include(e => e.Rol)
                .Include(e => e.TipoDocumento)
                .Include(e => e.Sexo)
                .FirstOrDefault(e => e.id_empleado == id);

            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // POST: EmpleadoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_agencia,id_rol,id_tipo_documento,id_sexo,numero_documento,nombres,apellidos,usuario,password_hash")] Empleado obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(obj.password_hash))
                {
                    ModelState.AddModelError("password_hash", "La contraseña es obligatoria para registrar un empleado.");
                }

                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    obj.created_at = DateTime.Now;
                    db.empleado.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Empleado registrado correctamente.";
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

        // POST: EmpleadoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_empleado,id_agencia,id_rol,id_tipo_documento,id_sexo,numero_documento,nombres,apellidos,usuario,password_hash,estado")] Empleado obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_empleado;
                var empleadoDb = db.empleado.Find(idBuscar);

                if (empleadoDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    empleadoDb.id_agencia = obj.id_agencia;
                    empleadoDb.id_rol = obj.id_rol;
                    empleadoDb.id_tipo_documento = obj.id_tipo_documento;
                    empleadoDb.id_sexo = obj.id_sexo;
                    empleadoDb.numero_documento = obj.numero_documento;
                    empleadoDb.nombres = obj.nombres;
                    empleadoDb.apellidos = obj.apellidos;
                    empleadoDb.usuario = obj.usuario;
                    empleadoDb.estado = obj.estado;

                    if (!string.IsNullOrWhiteSpace(obj.password_hash))
                    {
                        empleadoDb.password_hash = obj.password_hash;
                    }

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Empleado actualizado correctamente.";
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

        // POST: EmpleadoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_empleado")] Empleado obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_empleado;
                var empleado = db.empleado.Find(idBuscar);
                if (empleado != null)
                {
                    empleado.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El empleado fue deshabilitado.";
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

        // POST: EmpleadoController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_empleado")] Empleado obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_empleado;
                var empleado = db.empleado.Find(idBuscar);
                if (empleado != null)
                {
                    empleado.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El empleado fue habilitado nuevamente.";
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