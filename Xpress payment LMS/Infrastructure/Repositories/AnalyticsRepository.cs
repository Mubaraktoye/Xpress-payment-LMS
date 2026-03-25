using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Xpress_payment_LMS.Domain.Interfaces;
using Xpress_payment_LMS.Infrastructure.Data;

namespace Xpress_payment_LMS.Infrastructure.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly DapperContext _context;

        public AnalyticsRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LeaderboardEntry>> GetLeaderboardAsync()
        {
            var procedureName = "sp_GetLeaderboard";
            using (var connection = _context.CreateConnection())
            {
                var leaderboard = await connection.QueryAsync<LeaderboardEntry>(procedureName, commandType: CommandType.StoredProcedure);
                return leaderboard;
            }
        }
    }
}
