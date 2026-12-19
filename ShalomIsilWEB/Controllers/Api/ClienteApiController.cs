using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ClienteApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ClienteApiController(ApplicationDbContext db) => _db = db;

        // GET: api/ClienteApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetAll()
        {
            var lista = await SqlSpHelper.ConsultarAsync<Cliente>(_db, "SP_MostrarCliente");
            return Ok(lista);
        }

        // GET: api/ClienteApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Cliente>(
                _db,
                "SP_BuscarClienteXId",
                ("@id_cliente", id));

            var cliente = lista.FirstOrDefault();
            if (cliente is null)
                return NotFound(new { mensaje = "Cliente no encontrado." });

            return Ok(cliente);
        }

        // GET: api/ClienteApi/documento/71234567
        [HttpGet("documento/{numeroDocumento}")]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetByDocumento(string numeroDocumento)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Cliente>(
                _db,
                "SP_BuscarClienteXDocumento",
                ("@numero_documento", numeroDocumento));

            return Ok(lista);
        }

        // POST: api/ClienteApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Cliente model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarCliente",
                ("@id_tipo_documento", model.id_tipo_documento),
                ("@numero_documento", model.numero_documento),
                ("@id_sexo", model.id_sexo),
                ("@nombres_razon_social", model.nombres_razon_social),
                ("@telefono", model.telefono),
                ("@correo", model.correo),
                ("@direccion", model.direccion),
                ("@id_departamento", model.id_departamento),
                ("@id_provincia", model.id_provincia),
                ("@id_distrito", model.id_distrito),
                ("@password_hash", model.password_hash));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/ClienteApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Cliente model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarCliente",
                ("@id_cliente", id),
                ("@id_tipo_documento", model.id_tipo_documento),
                ("@numero_documento", model.numero_documento),
                ("@id_sexo", model.id_sexo),
                ("@nombres_razon_social", model.nombres_razon_social),
                ("@telefono", model.telefono),
                ("@correo", model.correo),
                ("@direccion", model.direccion),
                ("@id_departamento", model.id_departamento),
                ("@id_provincia", model.id_provincia),
                ("@id_distrito", model.id_distrito),
                ("@password_hash", model.password_hash),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/ClienteApi/5/enable
        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarCliente",
                ("@id_cliente", id));

            return NoContent();
        }

        // DELETE: api/ClienteApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarCliente",
                ("@id_cliente", id));

            return NoContent();
        }
    }
}