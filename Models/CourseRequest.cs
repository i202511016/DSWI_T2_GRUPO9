
using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_GRUPO9.Models;

public sealed class CourseRequest
{
    [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Ingrese un nombre válido.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "Los créditos deben estar entre 1 y 100.")]
    public int Credit { get; set; }

    [StringLength(255, ErrorMessage = "La descripción no puede superar los 255 caracteres.")]
    public string? Description { get; set; }
}
