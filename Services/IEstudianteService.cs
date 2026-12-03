
using DSWI_T2_GRUPO9.Models;

namespace DSWI_T2_GRUPO9.Services
{
    public interface IEstudianteService
    {
        Task<List<Course>> ObtenerCursosAsync();
        Task<List<Student>> ObtenerEstudiantesConCursosAsync();
        Task<bool> ExisteCorreoAsync(string email);
        Task<bool> RegistrarEstudianteAsync(RegistroEstudianteViewModel model);
    }
}
