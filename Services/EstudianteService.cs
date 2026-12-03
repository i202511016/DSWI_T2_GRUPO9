using DSWI_T2_GRUPO9.Models;
using DSWI_T2_GRUPO9.Repositories;

namespace DSWI_T2_GRUPO9.Services
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IEstudianteRepository _repository;

        public EstudianteService(IEstudianteRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Course>> ObtenerCursosAsync()
        {
            return _repository.ObtenerCursosAsync();
        }

        public Task<List<Student>> ObtenerEstudiantesConCursosAsync()
        {
            return _repository.ObtenerEstudiantesConCursosAsync();
        }

        public async Task RegistrarEstudianteAsync(RegistroEstudianteViewModel model)
        {
            var student = new Student
            {
                Name = model.Name,
                DateOfBirth = model.DateOfBirth,
                Email = model.Email
            };

            await _repository.RegistrarEstudianteConCursosAsync(student, model.SelectedCourseIds);
        }
    }
}