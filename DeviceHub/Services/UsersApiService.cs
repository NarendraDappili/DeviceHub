using System.Net.Http.Json;
using DeviceHub.Models;

namespace DeviceHub.Services;

public sealed class UsersApiService : IUsersApiService
{
    private readonly HttpClient _httpClient;

    public UsersApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ApiUser>> GetUsersAsync()
    {
        using HttpResponseMessage response = await _httpClient.GetAsync("users");
        await EnsureSuccessAsync(response);
        List<ApiUser>? users = await response.Content.ReadFromJsonAsync<List<ApiUser>>();
        return users ?? throw new InvalidDataException("The users API returned an empty response.");
    }

    public async Task<ApiUser> GetUserByIdAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        using HttpResponseMessage response = await _httpClient.GetAsync($"users/{id}");
        await EnsureSuccessAsync(response);
        ApiUser? user = await response.Content.ReadFromJsonAsync<ApiUser>();
        return user ?? throw new InvalidDataException($"The users API returned no user for id {id}.");
    }

    public async Task<ApiUser> CreateUserAsync(ApiUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("users", user);
        await EnsureSuccessAsync(response);
        ApiUser? created = await response.Content.ReadFromJsonAsync<ApiUser>();
        return created ?? throw new InvalidDataException("The users API returned no created user.");
    }

    public async Task<ApiUser> UpdateUserAsync(ApiUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(user.Id);
        using HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"users/{user.Id}", user);
        await EnsureSuccessAsync(response);
        ApiUser? updated = await response.Content.ReadFromJsonAsync<ApiUser>();
        return updated ?? throw new InvalidDataException("The users API returned no updated user.");
    }

    public async Task DeleteUserAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        using HttpResponseMessage response = await _httpClient.DeleteAsync($"users/{id}");
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string responseBody = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"Users API request failed with {(int)response.StatusCode} ({response.ReasonPhrase}). {responseBody}",
            inner: null,
            response.StatusCode);
    }
}
