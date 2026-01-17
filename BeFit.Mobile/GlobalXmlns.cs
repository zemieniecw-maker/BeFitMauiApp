using BeFit.Mobile.Services;
using BeFit.Mobile.Views;

namespace BeFit.Mobile;

public partial class AppShell : Shell
{
    private readonly AuthService _auth;

    public AppShell(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;

        _auth.AuthChanged += RebuildMenu;
        RebuildMenu();
    }

    private void RebuildMenu()
    {
        Items.Clear();

        // Publiczne: typy æwiczeñ (lista)
        Items.Add(new FlyoutItem
        {
            Title = "Typy æwiczeñ",
            Items =
            {
                new ShellContent { Title = "Przegl¹d", ContentTemplate = new DataTemplate(typeof(ExerciseTypesPage)) }
            }
        });

        if (!_auth.IsAuthenticated)
        {
            Items.Add(new FlyoutItem
            {
                Title = "Konto",
                Items =
                {
                    new ShellContent { Title = "Logowanie", ContentTemplate = new DataTemplate(typeof(LoginPage)) },
                    new ShellContent { Title = "Rejestracja", ContentTemplate = new DataTemplate(typeof(RegisterPage)) }
                }
            });
            return;
        }

        // Zalogowany: sesje, æwiczenia, statystyki
        Items.Add(new FlyoutItem
        {
            Title = "Trening",
            Items =
            {
                new ShellContent { Title = "Sesje treningowe", ContentTemplate = new DataTemplate(typeof(TrainingSessionsPage)) },
                new ShellContent { Title = "Wykonane æwiczenia", ContentTemplate = new DataTemplate(typeof(PerformedExercisesPage)) },
                new ShellContent { Title = "Statystyki (4 tyg.)", ContentTemplate = new DataTemplate(typeof(StatsPage)) }
            }
        });

        // Admin: zarz¹dzanie typami æwiczeñ (CRUD)
        if (_auth.IsAdmin)
        {
            Items.Add(new FlyoutItem
            {
                Title = "Administracja",
                Items =
                {
                    new ShellContent { Title = "Zarz¹dzaj typami", ContentTemplate = new DataTemplate(typeof(ExerciseTypesAdminPage)) }
                }
            });
        }

        Items.Add(new FlyoutItem
        {
            Title = "Konto",
            Items =
            {
                new ShellContent { Title = "Wyloguj", ContentTemplate = new DataTemplate(typeof(LogoutPage)) }
            }
        });
    }
}
