using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PaqueteApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PaqueteApiController(ApplicationDbContext db) => _db = db;

        // GET: api/PaqueteApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paquete>>> GetAll()
            => Ok(await SqlSpHelper.ConsultarAsync<Paquete>(_db, "SP_MostrarPaquete"));

        // GET: api/PaqueteApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Paquete>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Paquete>(
                _db,
                "SP_BuscarPaqueteXId",
                ("@id_paquete", id));

            var item = lista.FirstOrDefault();
            return item is null ? NotFound(new { mensaje = "Paquete no encontrado." }) : Ok(item);
        }

        // POST: api/PaqueteApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Paquete model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarPaquete",
                ("@id_envio", model.id_envio),
                ("@id_categoria", model.id_categoria),
                ("@peso_kg", model.peso_kg),
                ("@es_fragil", model.es_fragil));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/PaqueteApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Paquete model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarPaquete",
                ("@id_paquete", id),
                ("@id_envio", model.id_envio),
                ("@id_categoria", model.id_categoria),
                ("@peso_kg", model.peso_kg),
                ("@es_fragil", model.es_fragil));

            return NoContent();
        }
    }
}