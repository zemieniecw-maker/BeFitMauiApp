using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiClient _api;
    private readonly AuthService _auth;

    public LoginPage(ApiClient api, AuthService auth)
    {
        InitializeComponent();
        _api = api;
        _auth = auth;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _auth.LoadAsync();
        _api.SetBearer(_auth.Token);
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.Text = "";

        var dto = new LoginDto
        {
            Email = EmailEntry.Text?.Trim() ?? "",
            Password = PasswordEntry.Text ?? ""
        };

        var (ok, err, data) = await _api.PostAsync<LoginDto, AuthResult>("api/auth/login", dto);
        if (!ok || data is null)
        {
            ErrorLabel.Text = "Nie udało się zalogować.";
            return;
        }

        await _auth.SaveAsync(data);
        _api.SetBearer(_auth.Token);

        await DisplayAlert("Sukces", "Zalogowano.", "OK");
    }
}
