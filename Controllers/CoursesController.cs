
using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2_GRUPO9.Controllers;

public class CoursesController : Controller
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    // LISTAR CURSOS
    public async Task<IActionResult> Index()
    {
        var courses = await _courseService.ObtenerTodosAsync();

        return View(courses);
    }

    // VER DETALLES DE UN CURSO
    public async Task<IActionResult> Details(int id)
    {
        var course = await _courseService.ObtenerPorIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    // MOSTRAR FORMULARIO DE REGISTRO
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // REGISTRAR CURSO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid)
        {
            return View(course);
        }

        course.Name = course.Name.Trim();
        course.Description = course.Description?.Trim();

        await _courseService.CrearAsync(course);

        TempData["Success"] = "Curso registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // MOSTRAR FORMULARIO DE EDICIÓN
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courseService.ObtenerPorIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    // ACTUALIZAR CURSO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(course);
        }

        course.Name = course.Name.Trim();
        course.Description = course.Description?.Trim();

        var actualizado = await _courseService.ActualizarAsync(course);

        if (!actualizado)
        {
            return NotFound();
        }

        TempData["Success"] = "Curso actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }
}
