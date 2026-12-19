using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CategoriaPaqueteApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CategoriaPaqueteApiController(ApplicationDbContext db) => _db = db;

        // GET: api/CategoriaPaqueteApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaPaquete>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<CategoriaPaquete>(_db, "SP_MostrarCategoriaPaquete"));

        // GET: api/CategoriaPaqueteApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoriaPaquete>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<CategoriaPaquete>(
                _db,
                "SP_BuscarCategoriaPaqueteXId",
                ("@id_categoria", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Categoría de paquete no encontrada." }) : Ok(item);
        }

        // POST: api/CategoriaPaqueteApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriaPaquete model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarCategoriaPaquete",
                ("@nombre", model.nombre),
                ("@descripcion", model.descripcion));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/CategoriaPaqueteApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoriaPaquete model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarCategoriaPaquete",
                ("@id_categoria", id),
                ("@nombre", model.nombre),
                ("@descripcion", model.descripcion),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/CategoriaPaqueteApi/5/enable
        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarCategoriaPaquete",
                ("@id_categoria", id));

            return NoContent();
        }

        // DELETE: api/CategoriaPaqueteApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarCategoriaPaquete",
                ("@id_categoria", id));

            return NoContent();
        }
    }
}