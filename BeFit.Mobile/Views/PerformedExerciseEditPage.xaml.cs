using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class PerformedExerciseEditPage : ContentPage
{
    private readonly ApiClient _api;
    private readonly PerformedExerciseReadDto? _edit;
    private readonly Func<Task> _onSaved;

    private List<TrainingSessionReadDto> _sessions = new();
    private List<ExerciseTypeReadDto> _types = new();

    public PerformedExerciseEditPage(ApiClient api, PerformedExerciseReadDto? edit, Func<Task> onSaved)
    {
        InitializeComponent();
        _api = api;
        _edit = edit;
        _onSaved = onSaved;

        Title = edit is null ? "Dodaj ćwiczenie" : "Edytuj ćwiczenie";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPickersAsync();

        if (_edit is not null)
        {
            LoadEntry.Text = _edit.LoadKg.ToString();
            SetsEntry.Text = _edit.Sets.ToString();
            RepsEntry.Text = _edit.RepsPerSet.ToString();

            SessionPicker.SelectedItem = _sessions.FirstOrDefault(s => s.Id == _edit.TrainingSessionId);
            TypePicker.SelectedItem = _types.FirstOrDefault(t => t.Id == _edit.ExerciseTypeId);
        }
    }

    private async Task LoadPickersAsync()
    {
        _sessions = await _api.GetAsync<List<TrainingSessionReadDto>>("api/training-sessions") ?? new();
        _types = await _api.GetAsync<List<ExerciseTypeReadDto>>("api/exercise-types") ?? new();

        SessionPicker.ItemsSource = _sessions;
        SessionPicker.ItemDisplayBinding = new Binding(nameof(TrainingSessionReadDto.StartTime));

        TypePicker.ItemsSource = _types;
        TypePicker.ItemDisplayBinding = new Binding(nameof(ExerciseTypeReadDto.Name));
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.Text = "";

        if (SessionPicker.SelectedItem is not TrainingSessionReadDto sess)
        {
            ErrorLabel.Text = "Wybierz sesję.";
            return;
        }
        if (TypePicker.SelectedItem is not ExerciseTypeReadDto type)
        {
            ErrorLabel.Text = "Wybierz typ ćwiczenia.";
            return;
        }

        if (!decimal.TryParse(LoadEntry.Text, out var load) || load < 0 || load > 500)
        {
            ErrorLabel.Text = "Obciążenie: 0–500.";
            return;
        }
        if (!int.TryParse(SetsEntry.Text, out var sets) || sets < 1 || sets > 50)
        {
            ErrorLabel.Text = "Serie: 1–50.";
            return;
        }
        if (!int.TryParse(RepsEntry.Text, out var reps) || reps < 1 || reps > 200)
        {
            ErrorLabel.Text = "Powtórzenia: 1–200.";
            return;
        }

        var dto = new PerformedExerciseCreateUpdateDto
        {
            TrainingSessionId = sess.Id,
            ExerciseTypeId = type.Id,
            LoadKg = load,
            Sets = sets,
            RepsPerSet = reps
        };

        if (_edit is null)
        {
            var (ok, _, _) = await _api.PostAsync<PerformedExerciseCreateUpdateDto, PerformedExerciseReadDto>("api/performed-exercises", dto);
            if (!ok) { ErrorLabel.Text = "Nie udało się dodać."; return; }
        }
        else
        {
            var (ok, _) = await _api.PutAsync($"api/performed-exercises/{_edit.Id}", dto);
            if (!ok) { ErrorLabel.Text = "Nie udało się zapisać."; return; }
        }

        await _onSaved();
        await Navigation.PopAsync();
    }
}

