using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    [AutorizarPantalla("Empleado")]
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext db;

        public ClienteController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Cliente? cliente = null)
        {
            ViewBag.id_tipo_documento = new SelectList(
                db.tipo_documento.Where(t => t.estado == true).OrderBy(t => t.descripcion).ToList(),
                "id_tipo_documento",
                "descripcion",
                cliente?.id_tipo_documento
            );

            ViewBag.id_sexo = new SelectList(
                db.sexo.Where(s => s.estado == true).OrderBy(s => s.descripcion).ToList(),
                "id_sexo",
                "descripcion",
                cliente?.id_sexo
            );

            ViewBag.id_departamento = new SelectList(
                db.departamento.Where(d => d.estado == true).OrderBy(d => d.descripcion).ToList(),
                "id_departamento",
                "descripcion",
                cliente?.id_departamento
            );

            var provincias = cliente?.id_departamento != null
                ? db.provincia.Where(p => p.id_departamento == cliente.id_departamento && p.estado == true).OrderBy(p => p.descripcion).ToList()
                : new List<Provincia>();

            ViewBag.id_provincia = new SelectList(
                provincias,
                "id_provincia",
                "descripcion",
                cliente?.id_provincia
            );

            var distritos = cliente?.id_provincia != null
                ? db.distrito.Where(d => d.id_provincia == cliente.id_provincia && d.estado == true).OrderBy(d => d.descripcion).ToList()
                : new List<Distrito>();

            ViewBag.id_distrito = new SelectList(
                distritos,
                "id_distrito",
                "descripcion",
                cliente?.id_distrito
            );
        }

        // GET: ClienteController
        public IActionResult Index()
        {
            var lista = db.cliente
                .Include(c => c.TipoDocumento)
                .Include(c => c.Sexo)
                .Include(c => c.Departamento)
                .Include(c => c.Provincia)
                .Include(c => c.Distrito)
                .ToList();
            return View(lista);
        }

        // GET: ClienteController/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // GET: ClienteController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var cliente = db.cliente.Find(id);
            if (cliente == null) return NotFound();

            CargarCombos(cliente);
            return View(cliente);
        }

        // GET: ClienteController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var cliente = db.cliente
                .Include(c => c.TipoDocumento)
                .Include(c => c.Sexo)
                .Include(c => c.Departamento)
                .Include(c => c.Provincia)
                .Include(c => c.Distrito)
                .FirstOrDefault(c => c.id_cliente == id);

            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // GET: ClienteController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var cliente = db.cliente
                .Include(c => c.TipoDocumento)
                .Include(c => c.Sexo)
                .Include(c => c.Departamento)
                .Include(c => c.Provincia)
                .Include(c => c.Distrito)
                .FirstOrDefault(c => c.id_cliente == id);

            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // GET: ClienteController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var cliente = db.cliente
                .Include(c => c.TipoDocumento)
                .Include(c => c.Sexo)
                .Include(c => c.Departamento)
                .Include(c => c.Provincia)
                .Include(c => c.Distrito)
                .FirstOrDefault(c => c.id_cliente == id);

            if (cliente == null) return NotFound();
            return View(cliente);
        }

        // POST: ClienteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("id_tipo_documento,numero_documento,id_sexo,nombres_razon_social,telefono,correo,direccion,id_departamento,id_provincia,id_distrito,password_hash")] Cliente obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    obj.created_at = DateTime.Now;
                    db.cliente.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Cliente registrado correctamente.";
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

        // POST: ClienteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_cliente,id_tipo_documento,numero_documento,id_sexo,nombres_razon_social,telefono,correo,direccion,id_departamento,id_provincia,id_distrito,password_hash,estado")] Cliente obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_cliente;
                var clienteDb = db.cliente.Find(idBuscar);

                if (clienteDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    clienteDb.id_tipo_documento = obj.id_tipo_documento;
                    clienteDb.numero_documento = obj.numero_documento;
                    clienteDb.id_sexo = obj.id_sexo;
                    clienteDb.nombres_razon_social = obj.nombres_razon_social;
                    clienteDb.telefono = obj.telefono;
                    clienteDb.correo = obj.correo;
                    clienteDb.direccion = obj.direccion;
                    clienteDb.id_departamento = obj.id_departamento;
                    clienteDb.id_provincia = obj.id_provincia;
                    clienteDb.id_distrito = obj.id_distrito;
                    clienteDb.estado = obj.estado;

                    if (!string.IsNullOrWhiteSpace(obj.password_hash))
                    {
                        clienteDb.password_hash = obj.password_hash;
                    }

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Cliente actualizado correctamente.";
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

        // POST: ClienteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_cliente")] Cliente obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_cliente;
                var cliente = db.cliente.Find(idBuscar);
                if (cliente != null)
                {
                    cliente.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El cliente fue deshabilitado.";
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

        // POST: ClienteController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_cliente")] Cliente obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_cliente;
                var cliente = db.cliente.Find(idBuscar);
                if (cliente != null)
                {
                    cliente.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El cliente fue habilitado nuevamente.";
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