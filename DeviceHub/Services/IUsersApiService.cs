using DeviceHub.Models;

namespace DeviceHub.Services;

public interface IUsersApiService
{
    Task<List<ApiUser>> GetUsersAsync();
    Task<ApiUser> GetUserByIdAsync(int id);
    Task<ApiUser> CreateUserAsync(ApiUser user);
    Task<ApiUser> UpdateUserAsync(ApiUser user);
    Task DeleteUserAsync(int id);
}
