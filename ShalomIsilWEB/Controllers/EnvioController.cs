using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    [AutorizarPantalla("Envio")]
    public class EnvioController : Controller
    {
        private readonly ApplicationDbContext db;

        public EnvioController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(Envio? envio = null)
        {
            var clientes = db.cliente
                .Where(c => c.estado == true)
                .OrderBy(c => c.nombres_razon_social)
                .Select(c => new
                {
                    c.id_cliente,
                    Texto = $"{c.numero_documento} - {c.nombres_razon_social}"
                })
                .ToList();

            ViewBag.id_remitente = new SelectList(clientes, "id_cliente", "Texto", envio?.id_remitente);
            ViewBag.id_destinatario = new SelectList(clientes, "id_cliente", "Texto", envio?.id_destinatario);

            var agencias = db.agencia
                .Where(a => a.estado == true)
                .OrderBy(a => a.nombre)
                .Select(a => new
                {
                    a.id_agencia,
                    Texto = $"{a.codigo_agencia} - {a.nombre}"
                })
                .ToList();

            ViewBag.id_agencia_origen = new SelectList(agencias, "id_agencia", "Texto", envio?.id_agencia_origen);
            ViewBag.id_agencia_destino = new SelectList(agencias, "id_agencia", "Texto", envio?.id_agencia_destino);

            var empleados = db.empleado
                .Where(e => e.estado == true)
                .OrderBy(e => e.nombres)
                .Select(e => new
                {
                    e.id_empleado,
                    Texto = $"{e.nombres} {e.apellidos}".Trim()
                })
                .ToList();

            ViewBag.id_empleado_registro = new SelectList(empleados, "id_empleado", "Texto", envio?.id_empleado_registro);
        }

        // GET: EnvioController
        public IActionResult Index()
        {
            var lista = db.envio
                .Include(e => e.Remitente)
                .Include(e => e.Destinatario)
                .Include(e => e.AgenciaOrigen)
                .Include(e => e.AgenciaDestino)
                .Include(e => e.EmpleadoRegistro)
                .OrderByDescending(e => e.id_envio)
                .ToList();

            return View(lista);
        }

        // GET: EnvioController/Create
        public IActionResult Create()
        {
            var modeloInicial = new Envio
            {
                id_empleado_registro = HttpContext.Session.GetInt32("id_empleado") ?? 0,
                estado = "REGISTRADO",
                fecha_registro = DateTime.Now
            };

            CargarCombos(modeloInicial);
            return View(modeloInicial);
        }

        // GET: EnvioController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();
            var envio = db.envio.Find(id);
            if (envio == null) return NotFound();

            CargarCombos(envio);
            return View(envio);
        }

        // GET: EnvioController/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();
            var envio = db.envio
                .Include(e => e.Remitente)
                .Include(e => e.Destinatario)
                .Include(e => e.AgenciaOrigen)
                .Include(e => e.AgenciaDestino)
                .Include(e => e.EmpleadoRegistro)
                .FirstOrDefault(e => e.id_envio == id);

            if (envio == null) return NotFound();
            return View(envio);
        }

        // GET: EnvioController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();
            var envio = db.envio
                .Include(e => e.Remitente)
                .Include(e => e.Destinatario)
                .Include(e => e.AgenciaOrigen)
                .Include(e => e.AgenciaDestino)
                .Include(e => e.EmpleadoRegistro)
                .FirstOrDefault(e => e.id_envio == id);

            if (envio == null) return NotFound();
            return View(envio);
        }

        // POST: EnvioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("codigo,id_remitente,id_destinatario,id_agencia_origen,id_agencia_destino,id_empleado_registro,observaciones,tipo_comprobante,total_pagado,metodo_pago,dni_receptor,nombre_receptor")] Envio obj)
        {
            try
            {
                if (obj.id_empleado_registro == 0 && HttpContext.Session.GetInt32("id_empleado") != null)
                {
                    obj.id_empleado_registro = HttpContext.Session.GetInt32("id_empleado")!.Value;
                }

                if (ModelState.IsValid)
                {
                    obj.estado = "REGISTRADO";
                    obj.fecha_registro = DateTime.Now;
                    db.envio.Add(obj);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Envío registrado correctamente.";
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

        // POST: EnvioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("id_envio,codigo,id_remitente,id_destinatario,id_agencia_origen,id_agencia_destino,id_empleado_registro,estado,observaciones,tipo_comprobante,total_pagado,metodo_pago,dni_receptor,nombre_receptor,fecha_entrega")] Envio obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_envio;
                var envioDb = db.envio.Find(idBuscar);

                if (envioDb == null) return NotFound();

                if (ModelState.IsValid)
                {
                    envioDb.codigo = obj.codigo;
                    envioDb.id_remitente = obj.id_remitente;
                    envioDb.id_destinatario = obj.id_destinatario;
                    envioDb.id_agencia_origen = obj.id_agencia_origen;
                    envioDb.id_agencia_destino = obj.id_agencia_destino;
                    envioDb.id_empleado_registro = obj.id_empleado_registro;
                    envioDb.estado = obj.estado;
                    envioDb.observaciones = obj.observaciones;
                    envioDb.tipo_comprobante = obj.tipo_comprobante;
                    envioDb.total_pagado = obj.total_pagado;
                    envioDb.metodo_pago = obj.metodo_pago;
                    envioDb.dni_receptor = obj.dni_receptor;
                    envioDb.nombre_receptor = obj.nombre_receptor;
                    envioDb.fecha_entrega = obj.fecha_entrega;

                    db.SaveChanges();
                    TempData["MensajeExito"] = "Envío actualizado correctamente.";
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

        // POST: EnvioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, [Bind("id_envio")] Envio obj)
        {
            try
            {
                int idBuscar = id != 0 ? id : obj.id_envio;
                var envio = db.envio.Find(idBuscar);
                if (envio != null)
                {
                    envio.estado = "ANULADO";
                    db.SaveChanges();
                    TempData["MensajeExito"] = "El envío fue anulado correctamente.";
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