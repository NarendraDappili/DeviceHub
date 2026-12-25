using DeviceHub.Models;

namespace DeviceHub.Repositories;

public interface IUsersRepository
{
    Task<List<ApiUser>> GetUsersAsync();
    Task<ApiUser> GetUserByIdAsync(int id);
    Task<ApiUser> AddUserAsync(ApiUser user);
    Task<ApiUser> UpdateUserAsync(ApiUser user);
    Task DeleteUserAsync(int id);
}
