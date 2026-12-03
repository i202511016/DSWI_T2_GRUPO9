
using DSWI_T2_GRUPO9.Data;
using DSWI_T2_GRUPO9.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_GRUPO9.Repositories;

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
            .Include(student => student.StudentCourses)
            .ThenInclude(studentCourse => studentCourse.Course)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExisteCorreoAsync(string email)
    {
        return await _context.Students
            .AnyAsync(student => student.Email == email);
    }

    public async Task<bool> RegistrarEstudianteConCursosAsync(Student student, List<int> courseIds)
    {
        var uniqueCourseIds = courseIds.Distinct().ToList();

        if (uniqueCourseIds.Count == 0)
        {
            return false;
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var existingCourseCount = await _context.Courses
                .CountAsync(course => uniqueCourseIds.Contains(course.Id));

            if (existingCourseCount != uniqueCourseIds.Count)
            {
                await transaction.RollbackAsync();
                return false;
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var studentCourses = uniqueCourseIds.Select(courseId => new StudentCourse
            {
                StudentId = student.Id,
                CourseId = courseId
            });

            _context.StudentCourses.AddRange(studentCourses);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
