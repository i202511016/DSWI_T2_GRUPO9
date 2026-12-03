using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_GRUPO9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesApiController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesApiController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
        {
            var cursos = await _courseService.ObtenerTodosAsync();
            return Ok(cursos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var curso = await _courseService.ObtenerPorIdAsync(id);
            if (curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }

        [HttpPost]
        public async Task<ActionResult<Course>> PostCourse([FromBody] Course course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var creado = await _courseService.CrearAsync(course);
            return CreatedAtAction(nameof(GetCourse), new { id = creado.Id }, creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourse(int id, [FromBody] Course course)
        {
            if (id != course.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del curso.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var actualizado = await _courseService.ActualizarAsync(course);
            if (!actualizado)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}