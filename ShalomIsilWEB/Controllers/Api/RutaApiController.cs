using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RutaApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public RutaApiController(ApplicationDbContext db) => _db = db;

        // GET: api/RutaApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ruta>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<Ruta>(_db, "SP_MostrarRuta"));

        // GET: api/RutaApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Ruta>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Ruta>(
                _db,
                "SP_BuscarRutaXId",
                ("@id_ruta", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Ruta no encontrada." }) : Ok(item);
        }

        // POST: api/RutaApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ruta model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarRuta",
                ("@id_agencia_origen", model.id_agencia_origen),
                ("@id_agencia_destino", model.id_agencia_destino),
                ("@estado", model.estado));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/RutaApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Ruta model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarRuta",
                ("@id_ruta", id),
                ("@id_agencia_origen", model.id_agencia_origen),
                ("@id_agencia_destino", model.id_agencia_destino),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/RutaApi/5/estado
        [HttpPatch("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string estado)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_CambiarEstadoRuta",
                ("@id_ruta", id),
                ("@estado", estado));

            return NoContent();
        }
    }
}