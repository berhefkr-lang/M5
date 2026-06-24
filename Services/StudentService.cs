using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.DTOs;
using TmsApi.Models;

namespace TmsApi.Services;

public class StudentService
{
    private readonly TmsDbContext _context;

    public StudentService(TmsDbContext context)
    {
        _context = context;
    }

    // Pagination
    public async Task<List<Student>> GetPagedStudentsAsync(
        int page,
        CancellationToken cancellationToken = default)
    {
        const int pageSize = 20;

        return await _context.Students
            .OrderBy(s => s.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    // Top 5 courses by enrollment count
    public async Task<List<CourseEnrollmentSummary>> GetTopCoursesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Enrollments
            .GroupBy(e => e.Course.Title)
            .Select(g => new CourseEnrollmentSummary
            {
                CourseTitle = g.Key,
                EnrollmentCount = g.Count()
            })
            .OrderByDescending(x => x.EnrollmentCount)
            .Take(5)
            .ToListAsync(cancellationToken);
    }
}