using CommunityToolkit.Mvvm.ComponentModel;
using DeviceHub.Models;

namespace DeviceHub.ViewModels;

public partial class UserFormViewModel : ObservableObject
{
    private int _userId;
    private bool _isEditMode;
    private ApiUser? _originalUser;

    [ObservableProperty]
    private string pageTitle = "Add User";

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string website = string.Empty;

    [ObservableProperty]
    private string city = string.Empty;

    [ObservableProperty]
    private string companyName = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public bool IsEditMode => _isEditMode;

    public void Initialize(ApiUser? user)
    {
        _originalUser = user;
        _isEditMode = user is not null;
        PageTitle = _isEditMode ? "Edit User" : "Add User";

        if (user is null)
        {
            _userId = 0;
            Name = Username = Email = Phone = Website = City = CompanyName = string.Empty;
            return;
        }

        _userId = user.Id;
        Name = user.Name;
        Username = user.Username;
        Email = user.Email;
        Phone = user.Phone;
        Website = user.Website;
        City = user.Address.City;
        CompanyName = user.Company.Name;
    }

    public ApiUser CreateUserModel() => new()
    {
        Id = _userId,
        Name = Name.Trim(),
        Username = Username.Trim(),
        Email = Email.Trim(),
        Phone = Phone.Trim(),
        Website = Website.Trim(),
        Address = new UserAddress
        {
            Street = _originalUser?.Address.Street ?? string.Empty,
            Suite = _originalUser?.Address.Suite ?? string.Empty,
            City = City.Trim(),
            Zipcode = _originalUser?.Address.Zipcode ?? string.Empty,
            Geo = new UserGeo
            {
                Lat = _originalUser?.Address.Geo.Lat ?? string.Empty,
                Lng = _originalUser?.Address.Geo.Lng ?? string.Empty
            }
        },
        Company = new UserCompany
        {
            Name = CompanyName.Trim(),
            CatchPhrase = _originalUser?.Company.CatchPhrase ?? string.Empty,
            Bs = _originalUser?.Company.Bs ?? string.Empty
        }
    };

    public bool Validate() =>
        !string.IsNullOrWhiteSpace(Name) &&
        !string.IsNullOrWhiteSpace(Username) &&
        !string.IsNullOrWhiteSpace(Email) &&
        Email.Contains('@');
}
