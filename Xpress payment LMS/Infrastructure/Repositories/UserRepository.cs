using Dapper;
using System.Data;
using Xpress_payment_LMS.Domain.Entities;
using Xpress_payment_LMS.Domain.Interfaces;
using Xpress_payment_LMS.Infrastructure.Data;

namespace Xpress_payment_LMS.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            var procedureName = "sp_GetUserByUsername";
            var parameters = new DynamicParameters();
            parameters.Add("@Username", username, DbType.String, ParameterDirection.Input);

            using (var connection = _context.CreateConnection())
            {
                var user = await connection.QueryFirstOrDefaultAsync<User>(procedureName, parameters, commandType: CommandType.StoredProcedure);
                return user;
            }
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            var procedureName = "sp_GetUserByID";
            var parameters = new DynamicParameters();
            parameters.Add("@UserID", userId, DbType.Int32, ParameterDirection.Input);

            using (var connection = _context.CreateConnection())
            {
                var user = await connection.QueryFirstOrDefaultAsync<User>(procedureName, parameters, commandType: CommandType.StoredProcedure);
                return user;
            }
        }
    }
}
