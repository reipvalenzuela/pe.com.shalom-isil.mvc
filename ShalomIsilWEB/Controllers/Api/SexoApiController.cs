using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SexoApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public SexoApiController(ApplicationDbContext db) => _db = db;

        // GET: api/SexoApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sexo>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<Sexo>(_db, "SP_MostrarSexo"));

        // GET: api/SexoApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Sexo>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Sexo>(
                _db,
                "SP_BuscarSexoXId",
                ("@id_sexo", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Sexo no encontrado." }) : Ok(item);
        }

        // PATCH: api/SexoApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Sexo model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarSexo",
                ("@descripcion", model.descripcion),
                ("@estado", model.estado));

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Sexo model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarAgencia",
                ("@id_sexo", id),
                ("@descripcion", model.descripcion),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/SexoApi/5/enable
        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarSexo",
                ("@id_sexo", id));

            return NoContent();
        }

        // DELETE: api/SexoApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarSexo",
                ("@id_sexo", id));

            return NoContent();
        }
    }
}