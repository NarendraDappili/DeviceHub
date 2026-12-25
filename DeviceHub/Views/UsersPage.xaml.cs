using DeviceHub.Models;
using DeviceHub.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace DeviceHub.Views;

public partial class UsersPage : ContentPage
{
    private readonly UsersViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;

    public UsersPage(UsersViewModel viewModel, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _serviceProvider = serviceProvider;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.Users.Count == 0)
        {
            await _viewModel.LoadUsersAsync();
        }
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await _viewModel.LoadUsersAsync();
    }

    private async void OnAddUserClicked(object? sender, EventArgs e)
    {
        await OpenUserFormAsync(null);
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: ApiUser user })
        {
            await OpenUserFormAsync(user);
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: ApiUser user })
        {
            return;
        }

        bool confirm = await DisplayAlert("Delete User", $"Are you sure you want to delete {user.Name}?", "Delete", "Cancel");
        if (confirm)
        {
            await _viewModel.DeleteUserAsync(user);
        }
    }

    private async Task OpenUserFormAsync(ApiUser? user)
    {
        UserFormPage page = _serviceProvider.GetRequiredService<UserFormPage>();
        page.Initialize(user);
        page.SaveUser = async (model, isEdit) =>
        {
            if (isEdit)
            {
                await _viewModel.UpdateUserAsync(model);
            }
            else
            {
                await _viewModel.AddUserAsync(model);
            }
        };

        await Navigation.PushModalAsync(new NavigationPage(page));
    }
}
