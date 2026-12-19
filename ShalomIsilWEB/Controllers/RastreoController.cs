using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;
using System.Diagnostics;

namespace ShalomIsilWEB.Controllers
{
    public class RastreoViewModel
    {
        public string? CodigoBuscado { get; set; }
        public string? MensajeError { get; set; }
        public string EstadoActualTexto { get; set; } = "REGISTRADO";
        public DateTime? FechaUltimoEstado { get; set; }
        public string? AgenciaUltimoEstado { get; set; }
        public Envio? Envio { get; set; }
        public List<HistorialTrazabilidad> Historial { get; set; } = new();
    }

    public class RastreoController : Controller
    {
        private readonly ApplicationDbContext db;

        public RastreoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: /Rastreo o /Rastreo?codigo=SH-2026-00050
        public IActionResult Index(string? codigo)
        {
            var vm = new RastreoViewModel
            {
                CodigoBuscado = string.IsNullOrWhiteSpace(codigo) ? null : codigo.Trim()
            };

            if (!string.IsNullOrWhiteSpace(vm.CodigoBuscado))
            {
                CargarDatosRastreo(vm);
            }

            return View(vm);
        }

        // POST: /Rastreo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string? codigo, RastreoViewModel? formModel)
        {
            string codigoIngresado = (codigo ?? formModel?.CodigoBuscado ?? string.Empty).Trim();

            var vm = new RastreoViewModel
            {
                CodigoBuscado = string.IsNullOrWhiteSpace(codigoIngresado) ? null : codigoIngresado
            };

            if (string.IsNullOrWhiteSpace(codigoIngresado))
            {
                vm.MensajeError = "Ingresa el código del envío para consultar su seguimiento.";
                return View(vm);
            }

            CargarDatosRastreo(vm);
            return View(vm);
        }

        private void CargarDatosRastreo(RastreoViewModel vm)
        {
            try
            {
                string codigoUpper = vm.CodigoBuscado!.ToUpper();

                var envio = db.envio
                    .Include(e => e.Remitente)
                    .Include(e => e.Destinatario)
                    .Include(e => e.AgenciaOrigen)
                    .Include(e => e.AgenciaDestino)
                    .FirstOrDefault(e => e.codigo != null && e.codigo.ToUpper() == codigoUpper);

                if (envio == null)
                {
                    vm.MensajeError = $"No se encontró ningún envío con el código \"{vm.CodigoBuscado}\".";
                    return;
                }

                vm.Envio = envio;

                vm.Historial = db.historial_trazabilidad
                    .Include(h => h.Agencia)
                    .Include(h => h.EstadoTrazabilidad)
                    .Where(h => h.id_envio == envio.id_envio)
                    .OrderByDescending(h => h.fecha_hora)
                    .ThenByDescending(h => h.id_trazabilidad)
                    .ToList();

                var ultimoMovimiento = vm.Historial.FirstOrDefault();
                var estadoReciente = ultimoMovimiento?.EstadoTrazabilidad;

                vm.EstadoActualTexto = !string.IsNullOrWhiteSpace(estadoReciente?.codigo)
                    ? estadoReciente.codigo
                    : (!string.IsNullOrWhiteSpace(estadoReciente?.nombre_visible)
                        ? estadoReciente.nombre_visible
                        : (envio.estado ?? "REGISTRADO"));

                vm.FechaUltimoEstado = ultimoMovimiento?.fecha_hora ?? envio.fecha_registro;
                vm.AgenciaUltimoEstado = ultimoMovimiento?.Agencia?.nombre ?? envio.AgenciaOrigen?.nombre ?? "-";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                vm.MensajeError = "Ocurrió un error al consultar el seguimiento.";
            }
        }

        private bool EsUsuarioInterno()
        {
            var usuario = HttpContext.Session.GetString("usuemp");
            var rol = HttpContext.Session.GetString("rol");
            return !string.IsNullOrWhiteSpace(usuario) && !string.IsNullOrWhiteSpace(rol);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}