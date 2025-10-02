using Assignment.Data;
using Assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment.Controllers
{
    [Authorize] 
    [Route("")]
    [ApiController]
    public class ApplicantController : Controller
    {
        private readonly DatabaseContext _context;
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpPost("uploadResume")]
        [Authorize(Policy = "ApplicantOnly")]
        public async Task<IActionResult> UploadResume([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (fileExtension != ".pdf" && fileExtension != ".docx")
                return BadRequest("Only PDF and DOCX formats are allowed.");

            var filePath = $"Resumes/{Guid.NewGuid()}{fileExtension}"; 
            var mockExtractedData = "{\"Name\":\"John Doe\", \"Skills\":\"C#, .NET\"}";
            var profile = await _context.Profiles
                .SingleOrDefaultAsync(p => p.ApplicantId == CurrentUserId);

            if (profile == null)
                return NotFound("Applicant profile not found. Please re-signup.");

            profile.ResumeFileAddress = filePath;
            profile.ExtractedDataJson = mockExtractedData;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Resume uploaded and processed successfully." });
        }

        [HttpGet("jobs")]
        public async Task<IActionResult> GetJobs()
        {
            var jobs = await _context.Jobs
                .Select(j => new {
                    j.Id,
                    j.Title,
                    j.Description,
                    j.CompanyName,
                    j.PostedOn,
                    j.TotalApplications
                })
                .ToListAsync();

            return Ok(jobs);
        }

        [HttpGet("jobs/apply")]
        [Authorize(Policy = "ApplicantOnly")]
        public async Task<IActionResult> ApplyToJob([FromQuery] int job_id)
        {
            var applicantId = CurrentUserId;

            var job = await _context.Jobs.FindAsync(job_id);
            if (job == null) return NotFound("Job not found.");

            var profile = await _context.Profiles.SingleOrDefaultAsync(p => p.ApplicantId == applicantId);
            if (string.IsNullOrEmpty(profile?.ResumeFileAddress))
                return BadRequest("Please upload your resume before applying.");

            if (await _context.Applications.AnyAsync(a => a.JobId == job_id && a.ApplicantId == applicantId))
                return BadRequest("You have already applied for this job.");

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    _context.Applications.Add(new Application { JobId = job_id, ApplicantId = applicantId });
                    job.TotalApplications++;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Application failed: {ex.Message}");
                }
            }

            return Ok(new { message = "Application submitted successfully." });
        }
    }
}
