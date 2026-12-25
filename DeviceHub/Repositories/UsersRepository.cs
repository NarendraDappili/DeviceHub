using DeviceHub.Models;
using DeviceHub.Services;

namespace DeviceHub.Repositories;

public sealed class UsersRepository : IUsersRepository
{
    private readonly IUsersApiService _api;

    public UsersRepository(IUsersApiService api)
    {
        _api = api;
    }

    public Task<List<ApiUser>> GetUsersAsync() => _api.GetUsersAsync();
    public Task<ApiUser> GetUserByIdAsync(int id) => _api.GetUserByIdAsync(id);
    public Task<ApiUser> AddUserAsync(ApiUser user) => _api.CreateUserAsync(user);
    public Task<ApiUser> UpdateUserAsync(ApiUser user) => _api.UpdateUserAsync(user);
    public Task DeleteUserAsync(int id) => _api.DeleteUserAsync(id);
}
