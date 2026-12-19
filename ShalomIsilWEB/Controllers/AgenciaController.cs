using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    [AutorizarPantalla("Agencia")]
    public class AgenciaController : Controller
    {
        private readonly ApplicationDbContext db;

        public AgenciaController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Agencia? agencia = null)
        {
            ViewBag.id_departamento = new SelectList(
                db.departamento.Where(d => d.estado == true).OrderBy(d => d.descripcion).ToList(),
                "id_departamento",
                "descripcion",
                agencia?.id_departamento
            );

            var provincias = agencia?.id_departamento != null
                ? db.provincia.Where(p => p.id_departamento == agencia.id_departamento && p.estado == true).OrderBy(p => p.descripcion).ToList()
                : new List<Provincia>();

            ViewBag.id_provincia = new SelectList(
                provincias,
                "id_provincia",
                "descripcion",
                agencia?.id_provincia
            );

            var distritos = agencia?.id_provincia != null
                ? db.distrito.Where(d => d.id_provincia == agencia.id_provincia && d.estado == true).OrderBy(d => d.descripcion).ToList()
                : new List<Distrito>();

            ViewBag.id_distrito = new SelectList(
                distritos,
                "id_distrito",
                "descripcion",
                agencia?.id_distrito
            );
        }

        // GET: AgenciaController
        public IActionResult Index()
        {
            var lista = db.agencia
                .Include(a => a.Departamento)
                .Include(a => a.Provincia)
                .Include(a => a.Distrito)
                .ToList();
            return View(lista);
        }

        // GET: AgenciaController/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // GET: AgenciaController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var agencia = db.agencia.Find(id);
            if (agencia == null) return NotFound();

            CargarCombos(agencia);
            return View(agencia);
        }

        // GET: AgenciaController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var agencia = db.agencia
                .Include(a => a.Departamento)
                .Include(a => a.Provincia)
                .Include(a => a.Distrito)
                .FirstOrDefault(a => a.id_agencia == id);

            if (agencia == null) return NotFound();
            return View(agencia);
        }

        // GET: AgenciaController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var agencia = db.agencia
                .Include(a => a.Departamento)
                .Include(a => a.Provincia)
                .Include(a => a.Distrito)
                .FirstOrDefault(a => a.id_agencia == id);

            if (agencia == null) return NotFound();
            return View(agencia);
        }

        // GET: AgenciaController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var agencia = db.agencia
                .Include(a => a.Departamento)
                .Include(a => a.Provincia)
                .Include(a => a.Distrito)
                .FirstOrDefault(a => a.id_agencia == id);

            if (agencia == null) return NotFound();
            return View(agencia);
        }

        // POST: AgenciaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("codigo_agencia,nombre,direccion,telefono,id_departamento,id_provincia,id_distrito")] Agencia obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    db.agencia.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Agencia registrada correctamente.";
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

        // POST: AgenciaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_agencia,codigo_agencia,nombre,direccion,telefono,id_departamento,id_provincia,id_distrito,estado")] Agencia obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_agencia;
                var agenciaDb = db.agencia.Find(idBuscar);

                if (agenciaDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    agenciaDb.codigo_agencia = obj.codigo_agencia;
                    agenciaDb.nombre = obj.nombre;
                    agenciaDb.direccion = obj.direccion;
                    agenciaDb.telefono = obj.telefono;
                    agenciaDb.id_departamento = obj.id_departamento;
                    agenciaDb.id_provincia = obj.id_provincia;
                    agenciaDb.id_distrito = obj.id_distrito;
                    agenciaDb.estado = obj.estado;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Agencia actualizada correctamente.";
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

        // POST: AgenciaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_agencia")] Agencia obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_agencia;
                var agencia = db.agencia.Find(idBuscar);
                if (agencia != null)
                {
                    agencia.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La agencia fue deshabilitada.";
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

        // POST: AgenciaController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_agencia")] Agencia obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_agencia;
                var agencia = db.agencia.Find(idBuscar);
                if (agencia != null)
                {
                    agencia.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La agencia fue habilitada nuevamente.";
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