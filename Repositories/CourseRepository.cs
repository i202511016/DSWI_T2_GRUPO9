using DSWI_T2_GRUPO9.Data;
using DSWI_T2_GRUPO9.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO9.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AcademiaDbContext _context;

        public CourseRepository(AcademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> ObtenerTodosAsync()
        {
            return await _context.Courses.AsNoTracking().ToListAsync();
        }

        public async Task<Course?> ObtenerPorIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task<Course> CrearAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> ActualizarAsync(Course course)
        {
            var existente = await _context.Courses.FindAsync(course.Id);
            if (existente == null)
            {
                return false;
            }

            existente.Name = course.Name;
            existente.Credit = course.Credit;
            existente.Description = course.Description;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}