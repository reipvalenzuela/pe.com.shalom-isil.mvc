using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AgenciaApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AgenciaApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agencia>>> GetAll()
        {
            var lista = await SqlSpHelper.ConsultarAsync<Agencia>(_db, "SP_MostrarAgencia");
            return Ok(lista);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Agencia>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Agencia>(
                _db,
                "SP_BuscarAgenciaXId",
                ("@id_agencia", id));

            var item = lista.FirstOrDefault();
            if (item is null)
                return NotFound(new { mensaje = "Agencia no encontrada." });

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Agencia model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarAgencia",
                ("@codigo_agencia", model.codigo_agencia),
                ("@nombre", model.nombre),
                ("@direccion", model.direccion),
                ("@telefono", model.telefono),
                ("@id_departamento", model.id_departamento),
                ("@id_provincia", model.id_provincia),
                ("@id_distrito", model.id_distrito));

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Agencia model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarAgencia",
                ("@id_agencia", id),
                ("@codigo_agencia", model.codigo_agencia),
                ("@nombre", model.nombre),
                ("@direccion", model.direccion),
                ("@telefono", model.telefono),
                ("@id_departamento", model.id_departamento),
                ("@id_provincia", model.id_provincia),
                ("@id_distrito", model.id_distrito),
                ("@estado", model.estado));

            return NoContent();
        }

        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarAgencia",
                ("@id_agencia", id));

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarAgencia",
                ("@id_agencia", id));

            return NoContent();
        }
    }
}