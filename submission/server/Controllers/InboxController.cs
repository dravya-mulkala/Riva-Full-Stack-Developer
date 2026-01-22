using Microsoft.AspNetCore.Mvc;
using InboxEngine.Models;
using InboxEngine.Services;

namespace InboxEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InboxController : ControllerBase
{
    private readonly IPriorityScoringService _scoringService;
    private readonly ILogger<InboxController> _logger;

    public InboxController(IPriorityScoringService scoringService, ILogger<InboxController> logger)
    {
        _scoringService = scoringService;
        _logger = logger;
    }

    /// <summary>
    /// Calculates priority scores for a batch of emails and returns
    /// them sorted from highest to lowest priority.
    /// </summary>
    /// <param name="emails"></param>
    /// <returns></returns>
    [HttpPost("sort")]
    public IActionResult SortEmails([FromBody] List<Email> emails)
    {
        // Validate incoming request payload
        if (emails == null || !emails.Any())
            return BadRequest("Email list cannot be empty.");

        try
        {
            // Calculate a priority score for each email
            // and sort the list in descending order (highest first)
            var scoredEmails = emails.Select(email =>
            {
                email.PriorityScore = _scoringService.CalculatePriorityScore(email);
                return email;
            })
            .OrderByDescending(e => e.PriorityScore)
            .ToList();

            // Return the processed list back to the client
            return Ok(scoredEmails);
        }
        catch (Exception ex)
        {
            // Log the error
            _logger.LogError(ex, "Error processing emails");

            // Return a generic server error response to the client
            return StatusCode(500, "An error occurred while processing the request.");
        }
    }
}
