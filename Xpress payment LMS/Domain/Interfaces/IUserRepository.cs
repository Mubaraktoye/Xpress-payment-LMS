using Xpress_payment_LMS.Domain.Entities;

namespace Xpress_payment_LMS.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByIdAsync(int userId);
        // Add other user related methods as needed (e.g., CreateUser, UpdateUser)
    }
}
