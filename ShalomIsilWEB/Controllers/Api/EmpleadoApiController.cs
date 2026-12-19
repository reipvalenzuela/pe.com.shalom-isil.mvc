using Microsoft.AspNetCore.Mvc;
using ShalomIsilWEB.Helpers;
using ShalomIsilWEB.Models;
using ShalomIsilWEB.Models.db;

namespace ShalomIsilWEB.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmpleadoApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EmpleadoApiController(ApplicationDbContext db) => _db = db;

        // GET: api/EmpleadoApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetAll()
        {
            var lista = await SqlSpHelper.ConsultarAsync<Empleado>(_db, "SP_MostrarEmpleado");
            return Ok(lista);
        }

        // GET: api/EmpleadoApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Empleado>> GetById(int id)
        {
            var lista = await SqlSpHelper.ConsultarAsync<Empleado>(
                _db,
                "SP_BuscarEmpleadoXId",
                ("@id_empleado", id));

            var empleado = lista.FirstOrDefault();
            if (empleado is null)
                return NotFound(new { mensaje = "Empleado no encontrado." });

            return Ok(empleado);
        }

        // POST: api/EmpleadoApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Empleado model)
        {
            if (string.IsNullOrWhiteSpace(model.password_hash))
                ModelState.AddModelError(nameof(model.password_hash), "La contraseña es obligatoria para registrar un empleado.");

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_RegistrarEmpleado",
                ("@id_agencia", model.id_agencia),
                ("@id_rol", model.id_rol),
                ("@id_tipo_documento", model.id_tipo_documento),
                ("@id_sexo", model.id_sexo),
                ("@numero_documento", model.numero_documento),
                ("@nombres", model.nombres),
                ("@apellidos", model.apellidos),
                ("@usuario", model.usuario),
                ("@password_hash", model.password_hash));

            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT: api/EmpleadoApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Empleado model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_ActualizarEmpleado",
                ("@id_empleado", id),
                ("@id_agencia", model.id_agencia),
                ("@id_rol", model.id_rol),
                ("@id_tipo_documento", model.id_tipo_documento),
                ("@id_sexo", model.id_sexo),
                ("@numero_documento", model.numero_documento),
                ("@nombres", model.nombres),
                ("@apellidos", model.apellidos),
                ("@usuario", model.usuario),
                ("@password_hash", string.IsNullOrWhiteSpace(model.password_hash) ? null : model.password_hash),
                ("@estado", model.estado));

            return NoContent();
        }

        // PATCH: api/EmpleadoApi/5/enable
        [HttpPatch("{id:int}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_HabilitarEmpleado",
                ("@id_empleado", id));

            return NoContent();
        }

        // DELETE: api/EmpleadoApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await SqlSpHelper.EjecutarAsync(
                _db,
                "SP_EliminarEmpleado",
                ("@id_empleado", id));

            return NoContent();
        }
    }
}