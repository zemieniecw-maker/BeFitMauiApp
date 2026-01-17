using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class StatsPage : ContentPage
{
    private readonly ApiClient _api;

    public StatsPage(ApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var data = await _api.GetAsync<List<ExerciseStatsDto>>("api/stats/last-4-weeks");
        List.ItemsSource = data ?? new();
    }

    private async void OnRefreshClicked(object sender, EventArgs e) => await LoadAsync();
}
