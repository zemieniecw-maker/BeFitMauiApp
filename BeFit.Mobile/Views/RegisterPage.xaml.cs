using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class RegisterPage : ContentPage
{
    private readonly ApiClient _api;

    public RegisterPage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        ErrorLabel.Text = "";

        var dto = new RegisterDto
        {
            Email = EmailEntry.Text?.Trim() ?? "",
            Password = PasswordEntry.Text ?? ""
        };

        var (ok, err) = await _api.PostAsync("api/auth/register", dto);
        if (!ok)
        {
            ErrorLabel.Text = "Nie udało się zarejestrować (sprawdź e-mail/hasło).";
            return;
        }

        await DisplayAlert("Sukces", "Konto utworzone. Teraz możesz się zalogować.", "OK");
    }
}
