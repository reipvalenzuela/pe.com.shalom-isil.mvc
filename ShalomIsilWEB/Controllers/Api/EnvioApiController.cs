using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EnvioApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EnvioApiController(ApplicationDbContext db) => _db = db;

        // GET: api/EnvioApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Envio>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<Envio>(_db, "SP_MostrarEnvio"));

        // GET: api/EnvioApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Envio>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Envio>(
                _db,
                "SP_BuscarEnvioXId",
                ("@id_envio", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Envío no encontrado." }) : Ok(item);
        }

        // POST: api/EnvioApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Envio model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var idEmpleado = model.id_empleado_registro != 0
                ? model.id_empleado_registro
                : HttpContext.Session.GetInt32("id_empleado") ?? 0;

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarEnvio",
                ("@codigo", model.codigo),
                ("@id_remitente", model.id_remitente),
                ("@id_destinatario", model.id_destinatario),
                ("@id_agencia_origen", model.id_agencia_origen),
                ("@id_agencia_destino", model.id_agencia_destino),
                ("@id_empleado_registro", idEmpleado),
                ("@observaciones", model.observaciones),
                ("@tipo_comprobante", model.tipo_comprobante),
                ("@total_pagado", model.total_pagado),
                ("@metodo_pago", model.metodo_pago),
                ("@dni_receptor", model.dni_receptor),
                ("@nombre_receptor", model.nombre_receptor));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/EnvioApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Envio model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarEnvio",
                ("@id_envio", id),
                ("@codigo", model.codigo),
                ("@id_remitente", model.id_remitente),
                ("@id_destinatario", model.id_destinatario),
                ("@id_agencia_origen", model.id_agencia_origen),
                ("@id_agencia_destino", model.id_agencia_destino),
                ("@id_empleado_registro", model.id_empleado_registro),
                ("@estado", model.estado),
                ("@observaciones", model.observaciones),
                ("@tipo_comprobante", model.tipo_comprobante),
                ("@total_pagado", model.total_pagado),
                ("@metodo_pago", model.metodo_pago),
                ("@dni_receptor", model.dni_receptor),
                ("@nombre_receptor", model.nombre_receptor),
                ("@fecha_entrega", model.fecha_entrega));

            return NoContent();
        }

        //// PATCH: api/EnvioApi/5/estado
        //[HttpPatch("{id:int}/estado")]
        //public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string estado)
        //{
        //    await SqlSpHelper.EjecutarAsync(
        //        _db,
        //        "SP_CambiarEstadoEnvio",
        //        ("@id_envio", id),
        //        ("@estado", estado));

        //    return NoContent();
        //}

        //// PATCH: api/EnvioApi/5/entregar
        //[HttpPatch("{id:int}/entregar")]
        //public async Task<IActionResult> Entregar(int id, [FromQuery] string dniReceptor, [FromQuery] string nombreReceptor)
        //{
        //    await SqlSpHelper.EjecutarAsync(
        //        _db,
        //        "SP_EntregarEnvio",
        //        ("@id_envio", id),
        //        ("@dni_receptor", dniReceptor),
        //        ("@nombre_receptor", nombreReceptor));

        //    return NoContent();
        //}

        //// GET: api/EnvioApi/reporte
        //[HttpGet("reporte")]
        //public async Task<ActionResult<IEnumerable<Envio>>> Reporte([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        //{
        //    var lista = await SqlSpHelper.ConsultarAsync<Envio>(
        //        _db,
        //        "SP_ReporteEnvios",
        //        ("@fecha_inicio", fechaInicio),
        //        ("@fecha_fin", fechaFin));

        //    return Ok(lista);
        //}
    }
}