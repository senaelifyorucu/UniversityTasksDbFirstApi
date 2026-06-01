using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Services;

public interface ISubmissionService
{
    Task<SubmissionDto> CreateSubmission(
        CreateSubmissionDto dto);

    Task<SubmissionDto> GradeSubmission(
        int idSubmission,
        GradeSubmissionDto dto);

    Task DeleteSubmission(
        int idSubmission);
}