using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO9.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly IEstudianteService _estudianteService;

        public EstudiantesController(IEstudianteService estudianteService)
        {
            _estudianteService = estudianteService;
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
            if (model.SelectedCourseIds == null || !model.SelectedCourseIds.Any())
            {
                ModelState.AddModelError("SelectedCourseIds", "Debe seleccionar al menos un curso.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _estudianteService.RegistrarEstudianteAsync(model);
                    TempData["Success"] = "Estudiante y cursos registrados correctamente mediante transacción.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Error en la transacción: el correo electrónico ya existe o hubo un fallo en la base de datos. Se aplicó Rollback.");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error inesperado en la transacción (Rollback ejecutado): {ex.Message}");
                }
            }

            ViewBag.Courses = await _estudianteService.ObtenerCursosAsync();
            return View(model);
        }
    }
}