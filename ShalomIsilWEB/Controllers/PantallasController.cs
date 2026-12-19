using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class RolPantallaItemVm
    {
        public int IdPantalla { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string NombreVisible { get; set; } = string.Empty;
        public bool PantallaActiva { get; set; }
        public bool Asignado { get; set; }
    }

    public class AsignarPermisosVm
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        public List<RolPantallaItemVm> Pantallas { get; set; } = new();
    }

    [AutorizarPantalla("Pantallas", "Administrador")]
    public class PantallasController : Controller
    {
        private readonly ApplicationDbContext db;

        public PantallasController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: PantallasController
        public IActionResult Index()
        {
            var lista = db.pantalla
                .OrderBy(p => p.nombre_visible)
                .ToList();
            return View(lista);
        }

        // GET: PantallasController/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: PantallasController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var pantalla = db.pantalla.Find(id);
            if (pantalla == null) return NotFound();

            return View(pantalla);
        }

        // GET: PantallasController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var pantalla = db.pantalla
                .FirstOrDefault(p => p.id_pantalla == id);

            if (pantalla == null) return NotFound();
            return View(pantalla);
        }

        // GET: PantallasController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var pantalla = db.pantalla
                .FirstOrDefault(p => p.id_pantalla == id);

            if (pantalla == null) return NotFound();
            return View(pantalla);
        }

        // GET: PantallasController/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();
            var pantalla = db.pantalla
                .FirstOrDefault(p => p.id_pantalla == id);

            if (pantalla == null) return NotFound();
            return View(pantalla);
        }

        // POST: PantallasController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("clave,nombre_visible")] Pantalla obj)
        {
            try
            {
                obj.clave = (obj.clave ?? string.Empty).Trim();
                obj.nombre_visible = (obj.nombre_visible ?? string.Empty).Trim();

                if (db.pantalla.Any(p => p.clave.ToLower() == obj.clave.ToLower()))
                {
                    ModelState.AddModelError(nameof(obj.clave), "Ya existe una pantalla con esa clave.");
                }

                if (ModelState.IsValid)
                {
                    obj.estado = true;
                    db.pantalla.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Pantalla registrada correctamente.";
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

        // POST: PantallasController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_pantalla,clave,nombre_visible,estado")] Pantalla obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_pantalla;
                var pantallaDb = db.pantalla.Find(idBuscar);

                if (pantallaDb == null) return NotFound();

                obj.clave = (obj.clave ?? string.Empty).Trim();
                obj.nombre_visible = (obj.nombre_visible ?? string.Empty).Trim();

                if (db.pantalla.Any(p => p.clave.ToLower() == obj.clave.ToLower() && p.id_pantalla != idBuscar))
                {
                    ModelState.AddModelError(nameof(obj.clave), "Ya existe otra pantalla con esa clave.");
                }

                if (ModelState.IsValid)
                {
                    pantallaDb.clave = obj.clave;
                    pantallaDb.nombre_visible = obj.nombre_visible;
                    pantallaDb.estado = obj.estado;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Pantalla actualizada correctamente.";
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

        // POST: PantallasController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_pantalla")] Pantalla obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_pantalla;
                var pantalla = db.pantalla.Find(idBuscar);
                if (pantalla != null)
                {
                    pantalla.estado = false;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La pantalla fue deshabilitada.";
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

        // POST: PantallasController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int id, [Bind("id_pantalla")] Pantalla obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_pantalla;
                var pantalla = db.pantalla.Find(idBuscar);
                if (pantalla != null)
                {
                    pantalla.estado = true;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "La pantalla fue habilitada nuevamente.";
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

        // GET: PantallasController/Permisos?idRol=1
        public IActionResult Permisos(int? idRol)
        {
            var roles = db.rol
                .Where(r => r.estado)
                .OrderBy(r => r.descripcion)
                .ToList();

            var rolSeleccionado = roles.FirstOrDefault(r => r.id_rol == idRol) ?? roles.FirstOrDefault();
            ViewBag.Roles = new SelectList(roles, "id_rol", "descripcion", rolSeleccionado?.id_rol);

            var vm = new AsignarPermisosVm
            {
                IdRol = rolSeleccionado?.id_rol ?? 0,
                NombreRol = rolSeleccionado?.descripcion ?? "Sin rol"
            };

            if (rolSeleccionado != null)
            {
                var asignaciones = db.rol_pantalla
                    .Where(rp => rp.id_rol == rolSeleccionado.id_rol)
                    .ToDictionary(rp => rp.id_pantalla, rp => rp.activo);

                var pantallas = db.pantalla
                    .OrderBy(p => p.nombre_visible)
                    .ToList();

                vm.Pantallas = pantallas
                    .Select(p => new RolPantallaItemVm
                    {
                        IdPantalla = p.id_pantalla,
                        Clave = p.clave,
                        NombreVisible = p.nombre_visible,
                        PantallaActiva = p.estado,
                        Asignado = asignaciones.TryGetValue(p.id_pantalla, out var activo) && activo
                    }).ToList();
            }

            return View(vm);
        }

        // POST: PantallasController/Permisos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Permisos(AsignarPermisosVm model)
        {
            try
            {
                var rol = db.rol.FirstOrDefault(r => r.id_rol == model.IdRol);
                if (rol == null) return NotFound();

                var idsSeleccionados = model.Pantallas
                    .Where(p => p.Asignado)
                    .Select(p => p.IdPantalla)
                    .ToHashSet();

                var existentes = db.rol_pantalla
                    .Where(rp => rp.id_rol == rol.id_rol)
                    .ToDictionary(rp => rp.id_pantalla);

                var todasLasPantallas = db.pantalla.Select(p => p.id_pantalla).ToList();

                foreach (var idPantalla in todasLasPantallas)
                {
                    bool debeEstarActivo = idsSeleccionados.Contains(idPantalla);

                    if (existentes.TryGetValue(idPantalla, out var registro))
                    {
                        registro.activo = debeEstarActivo;
                    }
                    else if (debeEstarActivo)
                    {
                        db.rol_pantalla.Add(new RolPantalla
                        {
                            id_rol = rol.id_rol,
                            id_pantalla = idPantalla,
                            activo = true
                        });
                    }
                }

                db.SaveChanges();
                TempData["MensajeExito"] = $"Permisos actualizados para el perfil \"{rol.descripcion}\".";
                return RedirectToAction("Permisos", new { idRol = rol.id_rol });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return RedirectToAction("Permisos", new { idRol = model.IdRol });
            }
        }
    }
}