using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet("{idStudent}/dashboard")]
    public async Task<IActionResult> GetDashboard(int idStudent)
    {
        var student = await _context.Students
            .AsNoTracking()
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .Include(s => s.Submissions)
            .ThenInclude(sub => sub.Assignment)
            .FirstOrDefaultAsync(s => s.StudentId == idStudent);

        if (student == null)
        {
            return NotFound($"Student {idStudent} not found");
        }

        var result = new StudentDashboardDto
        {
            StudentId = student.StudentId,
            IndexNumber = student.IndexNumber,
            FullName = student.FullName,
            IsActive = student.IsActive,

            Enrollments = student.Enrollments
                .Select(e =>
                    $"{e.Course.Code} ({e.Status})")
                .ToList(),

            Submissions = student.Submissions
                .Select(s =>
                    $"{s.Assignment.Title} - {s.Status}")
                .ToList()
        };

        return Ok(result);
    }
}