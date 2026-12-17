using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class UbigeoController : Controller
    {
        private readonly ApplicationDbContext db;

        public UbigeoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: UbigeoController
        public IActionResult Index(int? idDepartamento = null, int? idProvincia = null)
        {
            try
            {
                var departamentos = db.departamento
                    .Where(d => d.estado == true)
                    .OrderBy(d => d.descripcion)
                    .ToList();

                var provincias = idDepartamento.HasValue
                    ? db.provincia
                        .Include(p => p.Departamento)
                        .Where(p => p.id_departamento == idDepartamento.Value && p.estado == true)
                        .OrderBy(p => p.descripcion)
                        .ToList()
                    : db.provincia
                        .Include(p => p.Departamento)
                        .Where(p => p.estado == true)
                        .OrderBy(p => p.descripcion)
                        .ToList();

                var distritos = idProvincia.HasValue
                    ? db.distrito
                        .Include(d => d.Provincia)
                        .Where(d => d.id_provincia == idProvincia.Value && d.estado == true)
                        .OrderBy(d => d.descripcion)
                        .ToList()
                    : idDepartamento.HasValue
                        ? db.distrito
                            .Include(d => d.Provincia)
                            .Where(d => d.Provincia != null && d.Provincia.id_departamento == idDepartamento.Value && d.estado == true)
                            .OrderBy(d => d.descripcion)
                            .ToList()
                        : db.distrito
                            .Include(d => d.Provincia)
                            .Where(d => d.estado == true)
                            .OrderBy(d => d.descripcion)
                            .ToList();

                ViewBag.Departamentos = departamentos;
                ViewBag.Provincias = provincias;
                ViewBag.Distritos = distritos;
                ViewBag.IdDepartamentoSeleccionado = idDepartamento;
                ViewBag.IdProvinciaSeleccionada = idProvincia;

                return View(departamentos);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ViewBag.Departamentos = new List<Departamento>();
                ViewBag.Provincias = new List<Provincia>();
                ViewBag.Distritos = new List<Distrito>();
                return View(new List<Departamento>());
            }
        }

        // GET: UbigeoController/Departamentos
        public IActionResult Departamentos()
        {
            var lista = db.departamento
                .Where(d => d.estado == true)
                .OrderBy(d => d.descripcion)
                .ToList();

            return View(lista);
        }

        // GET: UbigeoController/Provincias?idDepartamento=15
        public IActionResult Provincias(int? idDepartamento = null)
        {
            var query = db.provincia
                .Include(p => p.Departamento)
                .Where(p => p.estado == true);

            if (idDepartamento.HasValue)
            {
                query = query.Where(p => p.id_departamento == idDepartamento.Value);
            }

            var lista = query.OrderBy(p => p.descripcion).ToList();
            ViewBag.IdDepartamento = idDepartamento;
            return View(lista);
        }

        // GET: UbigeoController/Distritos?idProvincia=1501
        public IActionResult Distritos(int? idProvincia = null)
        {
            var query = db.distrito
                .Include(d => d.Provincia)
                    .ThenInclude(p => p!.Departamento)
                .Where(d => d.estado == true);

            if (idProvincia.HasValue)
            {
                query = query.Where(d => d.id_provincia == idProvincia.Value);
            }

            var lista = query.OrderBy(d => d.descripcion).ToList();
            ViewBag.IdProvincia = idProvincia;
            return View(lista);
        }

        // GET JSON para combos en cascada: /Ubigeo/ObtenerProvincias?idDepartamento=15
        [HttpGet]
        public JsonResult ObtenerProvincias(int idDepartamento)
        {
            var provincias = db.provincia
                .Where(p => p.id_departamento == idDepartamento && p.estado == true)
                .OrderBy(p => p.descripcion)
                .Select(p => new { p.id_provincia, p.descripcion })
                .ToList();

            return Json(provincias);
        }

        // GET JSON para combos en cascada: /Ubigeo/ObtenerDistritos?idProvincia=1501
        [HttpGet]
        public JsonResult ObtenerDistritos(int idProvincia)
        {
            var distritos = db.distrito
                .Where(d => d.id_provincia == idProvincia && d.estado == true)
                .OrderBy(d => d.descripcion)
                .Select(d => new { d.id_distrito, d.descripcion })
                .ToList();

            return Json(distritos);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}