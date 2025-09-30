using UserManagementAPI.Models;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User> GetUserAsync(int id) =>
            await _repo.GetByIdAsync(id);

        public async Task<IEnumerable<User>> GetUsersAsync(int pageNumber, int pageSize) =>
            await _repo.GetAllAsync(pageNumber, pageSize);

        public async Task<User> CreateUserAsync(User user)
        {
            if (string.IsNullOrEmpty(user.Password) || user.Password.Length < 6)
                throw new ArgumentException("Password must be at least 6 characters long.");

            return await _repo.AddAsync(user);
        }

        public async Task<User> UpdateUserAsync(int id, User user)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Name = user.Name;
            existing.Email = user.Email;
            existing.Password = user.Password;
            return await _repo.UpdateAsync(existing);
        }

        public async Task<bool> DeleteUserAsync(int id) =>
            await _repo.DeleteAsync(id);
    }
}
