using BeFit.Mobile.Services;

namespace BeFit.Mobile;

public partial class App : Application
{
    public App(AuthService auth, ApiClient api, AppShell shell)
    {
        InitializeComponent();
        MainPage = new NavigationPage(shell);
        Task.Run(async () =>
        {
            await auth.LoadAsync();
            api.SetBearer(auth.Token);
        });
    }
}
