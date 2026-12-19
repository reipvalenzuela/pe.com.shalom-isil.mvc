using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TipoDocumentoApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TipoDocumentoApiController(ApplicationDbContext db) => _db = db;

        // GET: api/TipoDocumentoApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<TipoDocumento>(_db, "SP_MostrarTipoDocumento"));

        // GET: api/TipoDocumentoApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TipoDocumento>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<TipoDocumento>(
                _db,
                "SP_BuscarTipoDocumentoXId",
                ("@id_tipo_documento", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Tipo de documento no encontrado." }) : Ok(item);
        }

        // PATCH: api/TipoDocumentoApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TipoDocumento model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarTipoDocumento",
                ("@descripcion", model.descripcion),
                ("@estado", model.estado));

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TipoDocumento model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarAgencia",
                ("@id_tipo_documento", id),
                ("@descripcion", model.descripcion),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/TipoDocumentoApi/5/enable
        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarTipoDocumento",
                ("@id_tipo_documento", id));

            return NoContent();
        }

        // DELETE: api/TipoDocumentoApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarTipoDocumento",
                ("@id_tipo_documento", id));

            return NoContent();
        }
    }
}