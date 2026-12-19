using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RolApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public RolApiController(ApplicationDbContext db) => _db = db;

        // GET: api/RolApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rol>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<Rol>(_db, "SP_MostrarRol"));

        // GET: api/RolApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Rol>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Rol>(
                _db,
                "SP_BuscarRolXId",
                ("@id_rol", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Rol no encontrado." }) : Ok(item);
        }

        // POST: api/RolApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Rol model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarRol",
                ("@descripcion", model.descripcion));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/RolApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Rol model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarRol",
                ("@id_rol", id),
                ("@descripcion", model.descripcion),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/RolApi/5/enable
        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarRol",
                ("@id_rol", id));

            return NoContent();
        }

        // DELETE: api/RolApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarRol",
                ("@id_rol", id));

            return NoContent();
        }
    }
}