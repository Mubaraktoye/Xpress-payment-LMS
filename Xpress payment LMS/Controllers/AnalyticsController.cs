using Microsoft.AspNetCore.Mvc;
using Xpress_payment_LMS.Domain.Interfaces; // For IAnalyticsRepository and LeaderboardEntry

namespace Xpress_payment_LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        public AnalyticsController(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        [HttpGet("leaderboard")]
        public async Task<IActionResult> GetLeaderboard()
        {
            var leaderboard = await _analyticsRepository.GetLeaderboardAsync();
            if (leaderboard == null || !leaderboard.Any())
            {
                return NotFound("No leaderboard data available.");
            }
            return Ok(leaderboard);
        }
    }
}
