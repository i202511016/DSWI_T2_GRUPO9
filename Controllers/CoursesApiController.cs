
using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_GRUPO9.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CourseResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CourseResponse>>> GetCourses()
    {
        var courses = await _courseService.ObtenerTodosAsync();

        return Ok(courses.Select(course => new CourseResponse(
            course.Id,
            course.Name,
            course.Credit,
            course.Description
        )));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponse>> GetCourse(int id)
    {
        var course = await _courseService.ObtenerPorIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(new CourseResponse(
            course.Id,
            course.Name,
            course.Credit,
            course.Description
        ));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CourseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseResponse>> PostCourse(CourseRequest request)
    {
        var course = new Course
        {
            Name = request.Name.Trim(),
            Credit = request.Credit,
            Description = request.Description?.Trim()
        };

        var created = await _courseService.CrearAsync(course);

        var response = new CourseResponse(
            created.Id,
            created.Name,
            created.Credit,
            created.Description
        );

        return CreatedAtAction(nameof(GetCourse), new { id = created.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutCourse(int id, CourseRequest request)
    {
        var course = new Course
        {
            Id = id,
            Name = request.Name.Trim(),
            Credit = request.Credit,
            Description = request.Description?.Trim()
        };

        var updated = await _courseService.ActualizarAsync(course);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}
