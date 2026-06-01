namespace UniversityTasksDbFirstApi.DTOs;

public class StudentDashboardDto
{
    public int StudentId { get; set; }

    public string IndexNumber { get; set; } = "";

    public string FullName { get; set; } = "";

    public bool IsActive { get; set; }

    public List<string> Enrollments { get; set; } = [];

    public List<string> Submissions { get; set; } = [];
}