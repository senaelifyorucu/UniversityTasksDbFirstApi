namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionDto
{
    public int SubmissionId { get; set; }

    public string Student { get; set; } = "";

    public string Assignment { get; set; } = "";

    public string RepositoryUrl { get; set; } = "";

    public string Status { get; set; } = "";

    public int? Score { get; set; }

    public string? Feedback { get; set; }
}