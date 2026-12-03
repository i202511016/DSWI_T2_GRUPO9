
using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO9.Controllers;

public class EstudiantesController : Controller
{
    private readonly IEstudianteService _estudianteService;
    private readonly ILogger<EstudiantesController> _logger;

    public EstudiantesController(IEstudianteService estudianteService, ILogger<EstudiantesController> logger)
    {
        _estudianteService = estudianteService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var estudiantes = await _estudianteService.ObtenerEstudiantesConCursosAsync();
        return View(estudiantes);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Courses = await _estudianteService.ObtenerCursosAsync();
        return View(new RegistroEstudianteViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegistroEstudianteViewModel model)
    {
        if (model.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(model.DateOfBirth),
                "La fecha de nacimiento no puede ser futura.");
        }

        if (model.SelectedCourseIds.Count == 0)
        {
            ModelState.AddModelError(nameof(model.SelectedCourseIds), "Debe seleccionar al menos un curso.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var existeCorreo = await _estudianteService.ExisteCorreoAsync(model.Email);

                if (existeCorreo)
                {
                    ModelState.AddModelError(nameof(model.Email), "Este correo electrónico ya se encuentra registrado.");
                }
                else
                {
                    var registrado = await _estudianteService.RegistrarEstudianteAsync(model);

                    if (!registrado)
                    {
                        ModelState.AddModelError(nameof(model.SelectedCourseIds), "Uno o más cursos ya no están disponibles. Actualiza la página y vuelve a seleccionarlos.");
                    }
                    else
                    {
                        TempData["Success"] = "El estudiante y sus cursos se registraron correctamente.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "No se pudo guardar el estudiante o uno de sus cursos.");
                ModelState.AddModelError(string.Empty, "No se pudo guardar el registro. Verifica que el correo no esté repetido y que los cursos sigan disponibles.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar al estudiante con sus cursos.");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el registro. No se guardó ningún dato.");
            }
        }

        ViewBag.Courses = await _estudianteService.ObtenerCursosAsync();
        return View(model);
    }
}
