using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class TrainingSessionsPage : ContentPage
{
    private readonly ApiClient _api;
    private TrainingSessionReadDto? _selected;

    public TrainingSessionsPage(ApiClient api)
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
        var data = await _api.GetAsync<List<TrainingSessionReadDto>>("api/training-sessions");
        List.ItemsSource = data ?? new();
        _selected = null;
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
        => _selected = e.CurrentSelection?.FirstOrDefault() as TrainingSessionReadDto;

    private async void OnRefreshClicked(object sender, EventArgs e) => await LoadAsync();

    private async void OnAddClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new TrainingSessionEditPage(_api, null, async () => await LoadAsync()));

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (_selected is null) return;
        await Navigation.PushAsync(new TrainingSessionEditPage(_api, _selected, async () => await LoadAsync()));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_selected is null) return;
        var ok = await DisplayAlert("Potwierdzenie", "Usunąć sesję?", "Tak", "Nie");
        if (!ok) return;

        var (done, _) = await _api.DeleteAsync($"api/training-sessions/{_selected.Id}");
        if (!done) await DisplayAlert("Błąd", "Nie udało się usunąć.", "OK");

        await LoadAsync();
    }
}
