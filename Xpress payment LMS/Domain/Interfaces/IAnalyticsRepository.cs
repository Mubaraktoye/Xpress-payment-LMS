using Xpress_payment_LMS.Domain.Entities;

namespace Xpress_payment_LMS.Domain.Interfaces
{
    public interface IAnalyticsRepository
    {
        Task<IEnumerable<LeaderboardEntry>> GetLeaderboardAsync();
        // Potentially other analytics methods
    }

    public class LeaderboardEntry
    {
        public int Ranking { get; set; }
        public string CategoryName { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CourseTitle { get; set; }
        public int Score { get; set; }
        public DateTime AttemptDate { get; set; }
    }
}
