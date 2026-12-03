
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

        public Task<bool> ExisteCorreoAsync(string email)
        {
            return _repository.ExisteCorreoAsync(email.Trim());
        }

        public async Task<bool> RegistrarEstudianteAsync(RegistroEstudianteViewModel model)
        {
            var student = new Student
            {
                Name = model.Name.Trim(),
                DateOfBirth = model.DateOfBirth,
                Email = model.Email.Trim()
            };

            return await _repository.RegistrarEstudianteConCursosAsync(
                student,
                model.SelectedCourseIds);
        }
    }
}
