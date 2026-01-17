using BeFit.Mobile.Services;
using BeFit.Mobile.Views;

namespace BeFit.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        // UWAGA: wpisz adres API z Twojego środowiska.
        // Dla Android Emulator często: https://10.0.2.2:5001
        // Dla Windows: https://localhost:5001
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://10.0.2.2:5001/")
        });

        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<AppShell>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<LogoutPage>();

        builder.Services.AddTransient<ExerciseTypesPage>();
        builder.Services.AddTransient<ExerciseTypesAdminPage>();
        builder.Services.AddTransient<ExerciseTypeEditPage>();

        builder.Services.AddTransient<TrainingSessionsPage>();
        builder.Services.AddTransient<TrainingSessionEditPage>();

        builder.Services.AddTransient<PerformedExercisesPage>();
        builder.Services.AddTransient<PerformedExerciseEditPage>();

        builder.Services.AddTransient<StatsPage>();

        return builder.Build();
    }
}
