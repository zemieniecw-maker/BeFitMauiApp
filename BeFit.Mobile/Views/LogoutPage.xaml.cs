using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class LogoutPage : ContentPage
{
    private readonly AuthService _auth;
    private readonly ApiClient _api;

    public LogoutPage(AuthService auth, ApiClient api)
    {
        InitializeComponent();
        _auth = auth;
        _api = api;
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await _auth.LogoutAsync();
        _api.SetBearer(null);
        await DisplayAlert("OK", "Wylogowano.", "OK");
    }
}

