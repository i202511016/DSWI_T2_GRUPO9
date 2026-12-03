using DSWI_T2_GRUPO9.Data;
using DSWI_T2_GRUPO9.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO9.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly AcademiaDbContext _context;

        public EstudianteRepository(AcademiaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> ObtenerCursosAsync()
        {
            return await _context.Courses.AsNoTracking().ToListAsync();
        }

        public async Task<List<Student>> ObtenerEstudiantesConCursosAsync()
        {
            return await _context.Students
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task RegistrarEstudianteConCursosAsync(Student student, List<int> courseIds)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                foreach (var courseId in courseIds)
                {
                    var studentCourse = new StudentCourse
                    {
                        StudentId = student.Id,
                        CourseId = courseId
                    };
                    _context.StudentCourses.Add(studentCourse);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}