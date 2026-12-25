using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Models;
using DeviceHub.Repositories;

namespace DeviceHub.ViewModels;

public partial class UsersViewModel : ObservableObject
{
    private const string AllCities = "All Cities";
    private const string AllCompanies = "All Companies";
    private readonly IUsersRepository _repository;

    public ObservableCollection<ApiUser> Users { get; } = new();
    public ObservableCollection<ApiUser> FilteredUsers { get; } = new();
    public ObservableCollection<string> AvailableCities { get; } = new();
    public ObservableCollection<string> AvailableCompanies { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "Tap Refresh to load users.";

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string selectedCity = AllCities;

    [ObservableProperty]
    private string selectedCompany = AllCompanies;

    [ObservableProperty]
    private string selectedSortOption = "Name";

    [ObservableProperty]
    private string selectedSortDirection = "Ascending";

    public int TotalUsers => Users.Count;
    public int FilteredCount => FilteredUsers.Count;

    public UsersViewModel(IUsersRepository repository)
    {
        _repository = repository;
        AvailableCities.Add(AllCities);
        AvailableCompanies.Add(AllCompanies);
    }

    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnSelectedCityChanged(string value) => ApplyFilters();
    partial void OnSelectedCompanyChanged(string value) => ApplyFilters();
    partial void OnSelectedSortOptionChanged(string value) => ApplyFilters();
    partial void OnSelectedSortDirectionChanged(string value) => ApplyFilters();

    [RelayCommand]
    public async Task LoadUsersAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Loading users...";
            List<ApiUser> users = await _repository.GetUsersAsync();
            Users.Clear();
            foreach (ApiUser user in users)
            {
                Users.Add(user);
            }

            BuildFilterOptions();
            OnPropertyChanged(nameof(TotalUsers));
            ApplyFilters();
            StatusMessage = $"{TotalUsers} users loaded.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading users: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void BuildFilterOptions()
    {
        string previousCity = SelectedCity;
        string previousCompany = SelectedCompany;

        AvailableCities.Clear();
        AvailableCompanies.Clear();
        AvailableCities.Add(AllCities);
        AvailableCompanies.Add(AllCompanies);

        IEnumerable<string> cities = Users
            .Select(user => user.Address?.City)
            .Where(city => !string.IsNullOrWhiteSpace(city))
            .Select(city => city!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(city => city, StringComparer.OrdinalIgnoreCase);
        foreach (string city in cities)
        {
            AvailableCities.Add(city);
        }

        IEnumerable<string> companies = Users
            .Select(user => user.Company?.Name)
            .Where(company => !string.IsNullOrWhiteSpace(company))
            .Select(company => company!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(company => company, StringComparer.OrdinalIgnoreCase);
        foreach (string company in companies)
        {
            AvailableCompanies.Add(company);
        }

        SelectedCity = AvailableCities.Contains(previousCity, StringComparer.OrdinalIgnoreCase)
            ? previousCity
            : AllCities;
        SelectedCompany = AvailableCompanies.Contains(previousCompany, StringComparer.OrdinalIgnoreCase)
            ? previousCompany
            : AllCompanies;
    }

    private void ApplyFilters()
    {
        IEnumerable<ApiUser> query = Users;
        string search = SearchText.Trim();
        if (search.Length > 0)
        {
            query = query.Where(user =>
                Contains(user.Name, search) ||
                Contains(user.Username, search) ||
                Contains(user.Email, search) ||
                Contains(user.Phone, search) ||
                Contains(user.Website, search) ||
                Contains(user.Address?.City, search) ||
                Contains(user.Company?.Name, search));
        }

        if (!string.IsNullOrWhiteSpace(SelectedCity) && SelectedCity != AllCities)
        {
            query = query.Where(user => string.Equals(
                user.Address?.City,
                SelectedCity,
                StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(SelectedCompany) && SelectedCompany != AllCompanies)
        {
            query = query.Where(user => string.Equals(
                user.Company?.Name,
                SelectedCompany,
                StringComparison.OrdinalIgnoreCase));
        }

        query = ApplySorting(query);
        FilteredUsers.Clear();
        foreach (ApiUser user in query)
        {
            FilteredUsers.Add(user);
        }

        OnPropertyChanged(nameof(FilteredCount));
        OnPropertyChanged(nameof(TotalUsers));
        StatusMessage = $"Showing {FilteredCount} of {TotalUsers} users.";
    }

    private IEnumerable<ApiUser> ApplySorting(IEnumerable<ApiUser> query)
    {
        bool ascending = SelectedSortDirection != "Descending";
        return SelectedSortOption switch
        {
            "Email" => ascending
                ? query.OrderBy(user => user.Email, StringComparer.OrdinalIgnoreCase)
                : query.OrderByDescending(user => user.Email, StringComparer.OrdinalIgnoreCase),
            "Company" => ascending
                ? query.OrderBy(user => user.Company?.Name, StringComparer.OrdinalIgnoreCase)
                : query.OrderByDescending(user => user.Company?.Name, StringComparer.OrdinalIgnoreCase),
            _ => ascending
                ? query.OrderBy(user => user.Name, StringComparer.OrdinalIgnoreCase)
                : query.OrderByDescending(user => user.Name, StringComparer.OrdinalIgnoreCase)
        };
    }

    private static bool Contains(string? source, string search) =>
        source?.Contains(search, StringComparison.OrdinalIgnoreCase) == true;

    [RelayCommand]
    public void ClearFilters()
    {
        SearchText = string.Empty;
        SelectedCity = AllCities;
        SelectedCompany = AllCompanies;
        SelectedSortOption = "Name";
        SelectedSortDirection = "Ascending";
        ApplyFilters();
    }

    public async Task AddUserAsync(ApiUser user)
    {
        try
        {
            IsBusy = true;
            ApiUser created = await _repository.AddUserAsync(user);
            Users.Insert(0, created);
            BuildFilterOptions();
            OnPropertyChanged(nameof(TotalUsers));
            ApplyFilters();
            StatusMessage = "User added successfully. JSONPlaceholder does not persist this change on the server.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error adding user: {ex.Message}";
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task UpdateUserAsync(ApiUser user)
    {
        try
        {
            IsBusy = true;
            ApiUser updated = await _repository.UpdateUserAsync(user);
            int index = -1;
            for (int i = 0; i < Users.Count; i++)
            {
                if (Users[i].Id == user.Id)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
            {
                Users[index] = updated;
            }

            BuildFilterOptions();
            ApplyFilters();
            StatusMessage = "User updated successfully. JSONPlaceholder does not persist this change on the server.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error updating user: {ex.Message}";
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task DeleteUserAsync(ApiUser? user)
    {
        if (user is null || IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            await _repository.DeleteUserAsync(user.Id);
            Users.Remove(user);
            BuildFilterOptions();
            OnPropertyChanged(nameof(TotalUsers));
            ApplyFilters();
            StatusMessage = "User deleted successfully. JSONPlaceholder does not persist this change on the server.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error deleting user: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
