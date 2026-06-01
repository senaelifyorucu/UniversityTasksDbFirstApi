using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public class SubmissionService : ISubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(
        UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<SubmissionDto> CreateSubmission(
        CreateSubmissionDto dto)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(
                s => s.StudentId == dto.StudentId);

        if (student == null)
            throw new Exception("Student not found");

        if (!student.IsActive)
            throw new Exception("Student is inactive");

        var assignment = await _context.Assignments
            .FirstOrDefaultAsync(
                a => a.AssignmentId == dto.AssignmentId);

        if (assignment == null)
            throw new Exception("Assignment not found");

        if (!assignment.IsPublished)
            throw new Exception("Assignment not published");

        var enrollmentExists =
            await _context.Enrollments.AnyAsync(e =>
                e.StudentId == dto.StudentId &&
                e.CourseId == assignment.CourseId &&
                (e.Status == "Active" ||
                 e.Status == "Completed"));

        if (!enrollmentExists)
            throw new Exception(
                "Student not enrolled");

        var alreadyExists =
            await _context.Submissions.AnyAsync(s =>
                s.StudentId == dto.StudentId &&
                s.AssignmentId == dto.AssignmentId);

        if (alreadyExists)
            throw new Exception(
                "Submission already exists");

        if (string.IsNullOrWhiteSpace(
                dto.RepositoryUrl))
            throw new Exception(
                "Repository URL required");

        if (!dto.RepositoryUrl.StartsWith(
                "https://"))
            throw new Exception(
                "Repository URL invalid");

        var status =
            DateTime.Now > assignment.DueDate
                ? "Late"
                : "Submitted";

        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = DateTime.Now,
            Status = status
        };

        _context.Submissions.Add(submission);

        await _context.SaveChangesAsync();

        return new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            Student = student.FullName,
            Assignment = assignment.Title,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };
    }

    public async Task<SubmissionDto> GradeSubmission(
        int idSubmission,
        GradeSubmissionDto dto)
    {
        var submission =
            await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(
                    s => s.SubmissionId == idSubmission);

        if (submission == null)
        {
            throw new Exception(
                "Submission not found");
        }

        if (dto.Score < 0)
        {
            throw new Exception(
                "Score cannot be negative");
        }

        if (dto.Score >
            submission.Assignment.MaxPoints)
        {
            throw new Exception(
                $"Score cannot exceed {submission.Assignment.MaxPoints}");
        }

        submission.Score = dto.Score;

        submission.Feedback = dto.Feedback;

        submission.Status = "Graded";

        await _context.SaveChangesAsync();

        return new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            Student = submission.Student.FullName,
            Assignment = submission.Assignment.Title,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };
    }

    public async Task DeleteSubmission(
        int idSubmission)
    {
        var submission =
            await _context.Submissions
                .FirstOrDefaultAsync(
                    s => s.SubmissionId == idSubmission);

        if (submission == null)
        {
            throw new Exception(
                "Submission not found");
        }

        if (submission.Status == "Graded")
        {
            throw new Exception(
                "Graded submissions cannot be deleted");
        }

        _context.Submissions.Remove(submission);

        await _context.SaveChangesAsync();
    }
}