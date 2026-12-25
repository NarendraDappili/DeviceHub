using DeviceHub.Models;
using DeviceHub.ViewModels;

namespace DeviceHub.Views;

public partial class UserFormPage : ContentPage
{
    private readonly UserFormViewModel _viewModel;

    public Func<ApiUser, bool, Task>? SaveUser { get; set; }

    public UserFormPage(UserFormViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void Initialize(ApiUser? user) => _viewModel.Initialize(user);

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy)
        {
            return;
        }

        if (!_viewModel.Validate())
        {
            await DisplayAlert("Validation", "Name, username and a valid email are required.", "OK");
            return;
        }

        try
        {
            _viewModel.IsBusy = true;
            ApiUser model = _viewModel.CreateUserModel();
            if (SaveUser is not null)
            {
                await SaveUser(model, _viewModel.IsEditMode);
            }

            await DisplayAlert("Success", "User saved successfully.", "OK");
            await Navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
