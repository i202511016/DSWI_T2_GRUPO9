
using DSWI_T2_GRUPO9.Models;

namespace DSWI_T2_GRUPO9.Repositories
{
    public interface IEstudianteRepository
    {
        Task<List<Course>> ObtenerCursosAsync();
        Task<List<Student>> ObtenerEstudiantesConCursosAsync();
        Task<bool> ExisteCorreoAsync(string email);
        Task<bool> RegistrarEstudianteConCursosAsync(Student student, List<int> courseIds);
    }
}
