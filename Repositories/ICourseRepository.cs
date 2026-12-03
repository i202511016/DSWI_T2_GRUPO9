using DSWI_T2_GRUPO9.Models;

namespace DSWI_T2_GRUPO9.Repositories
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> ObtenerTodosAsync();
        Task<Course?> ObtenerPorIdAsync(int id);
        Task<Course> CrearAsync(Course course);
        Task<bool> ActualizarAsync(Course course);
    }
}