using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Repositories;

namespace DSWI_T2_GRUPO9.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Course>> ObtenerTodosAsync()
        {
            return _repository.ObtenerTodosAsync();
        }

        public Task<Course?> ObtenerPorIdAsync(int id)
        {
            return _repository.ObtenerPorIdAsync(id);
        }

        public Task<Course> CrearAsync(Course course)
        {
            return _repository.CrearAsync(course);
        }

        public Task<bool> ActualizarAsync(Course course)
        {
            return _repository.ActualizarAsync(course);
        }
    }
}