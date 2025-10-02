using Assignment.Data;
using Assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    [Route("admin")]
    [ApiController]
    public class AdminController:ControllerBase
    {
        private readonly DatabaseContext _context;

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        public AdminController(DatabaseContext context) => _context = context;

        [HttpPost("job")]
        public async Task<IActionResult> CreateJob([FromBody] JobCreateDto model)
        {
            var job = new Job
            {
                Title = model.Title,
                Description = model.Description,
                CompanyName = model.CompanyName,
                PostedById = CurrentUserId
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetJob), new { job_id = job.Id }, job);
        }

        [HttpGet("job/{job_id}")]
        public async Task<IActionResult> GetJob(int job_id)
        {
            var job = await _context.Jobs.FindAsync(job_id);
            if (job == null) return NotFound("Job not found.");

            var applicants = await _context.Applications
                .Where(a => a.JobId == job_id)
                .Select(a => new
                {
                    a.ApplicantId,
                    a.Applicant.Name,
                    a.Applicant.Email,
                    a.AppliedOn
                })
                .ToListAsync();

            return Ok(new
            {
                Job = job,
                Applicants = applicants
            });
        }

        [HttpGet("applicants")]
        public async Task<IActionResult> GetAllApplicants()
        {
            var applicants = await _context.Users
                .Where(u => u.UserType == UserType.Applicant)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.ProfileHeadline,
                    ResumeUploaded = u.Profile != null && u.Profile.ResumeFileAddress != null
                })
                .ToListAsync();

            return Ok(applicants);
        }

        [HttpGet("applicant/{applicant_id}")]
        public async Task<IActionResult> GetApplicantExtractedData(int applicant_id)
        {
            var applicantData = await _context.Users
                .Include(u => u.Profile)
                .Where(u => u.Id == applicant_id && u.UserType == UserType.Applicant)
                .Select(u => new
                {
                    u.Name,
                    u.Email,
                    u.Address,
                    u.ProfileHeadline,
                    ExtractedData = u.Profile.ExtractedDataJson
                })
                .SingleOrDefaultAsync();

            if (applicantData == null) return NotFound("Applicant not found.");

            return Ok(applicantData);
        }
    }
}
