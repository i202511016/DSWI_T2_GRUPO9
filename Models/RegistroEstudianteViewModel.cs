
using System.ComponentModel.DataAnnotations;

namespace DSWI_T2_GRUPO9.Models;

public class RegistroEstudianteViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Ingrese un nombre válido.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [CustomValidation(typeof(RegistroEstudianteViewModel), nameof(ValidarFechaNacimiento))]
    public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-18));

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
    [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres.")]
    [RegularExpression(@"^\S+@\S+\.\S+$", ErrorMessage = "El correo no debe contener espacios.")]
    public string Email { get; set; } = string.Empty;

    public List<int> SelectedCourseIds { get; set; } = [];

    public static ValidationResult? ValidarFechaNacimiento(DateOnly fecha)
    {
        if (fecha > DateOnly.FromDateTime(DateTime.Today))
        {
            return new ValidationResult("La fecha de nacimiento no puede ser futura.");
        }

        return ValidationResult.Success;
    }
}
