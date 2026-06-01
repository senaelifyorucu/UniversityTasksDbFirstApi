using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubmissionController : ControllerBase
{
    private readonly ISubmissionService _submissionService;

    public SubmissionController(
        ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubmission(
        CreateSubmissionDto dto)
    {
        try
        {
            var result =
                await _submissionService
                    .CreateSubmission(dto);

            return Created("", result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> GradeSubmission(
        int idSubmission,
        GradeSubmissionDto dto)
    {
        try
        {
            var result =
                await _submissionService
                    .GradeSubmission(
                        idSubmission,
                        dto);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> DeleteSubmission(
        int idSubmission)
    {
        try
        {
            await _submissionService
                .DeleteSubmission(
                    idSubmission);

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}