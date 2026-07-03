using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly TmsDbContext _context;

    public StudentsController(TmsDbContext context)
    {
        _context = context;
    }

    // =========================
    // ❌ BAD: N+1 PROBLEM
    // =========================
    [HttpGet("nplus1-bad")]
    public async Task<IActionResult> GetBad(CancellationToken cancellationToken)
    {
        var students = await _context.Students
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var s in students)
        {
            var count = await _context.Enrollments
                .AsNoTracking()
                .CountAsync(e => e.StudentId == s.Id, cancellationToken);

            Console.WriteLine($"{s.Name}: {count}");
        }

        return Ok("Check console logs for N+1 queries");
    }

    // =========================
    // ✅ GOOD: FIXED VERSION
    // =========================
    [HttpGet("nplus1-good")]
    public async Task<IActionResult> GetGood(CancellationToken cancellationToken)
    {
        var report = await _context.Students
            .AsNoTracking()
            .Select(s => new
            {
                s.Name,
                EnrollmentCount = s.Enrollments.Count()
            })
            .ToListAsync(cancellationToken);

        foreach (var r in report)
        {
            Console.WriteLine($"{r.Name}: {r.EnrollmentCount}");
        }

        return Ok(report);
    }
}