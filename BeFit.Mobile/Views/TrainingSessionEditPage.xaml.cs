using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class TrainingSessionEditPage : ContentPage
{
    private readonly ApiClient _api;
    private readonly TrainingSessionReadDto? _edit;
    private readonly Func<Task> _onSaved;

    public TrainingSessionEditPage(ApiClient api, TrainingSessionReadDto? edit, Func<Task> onSaved)
    {
        InitializeComponent();
        _api = api;
        _edit = edit;
        _onSaved = onSaved;

        Title = edit is null ? "Dodaj sesję" : "Edytuj sesję";

        var now = DateTime.Now;
        if (edit is null)
        {
            StartDate.Date = now.Date;
            StartTime.Time = now.TimeOfDay;
            EndDate.Date = now.Date;
            EndTime.Time = now.AddHours(1).TimeOfDay;
        }
        else
        {
            StartDate.Date = edit.StartTime.ToLocalTime().Date;
            StartTime.Time = edit.StartTime.ToLocalTime().TimeOfDay;
            EndDate.Date = edit.EndTime.ToLocalTime().Date;
            EndTime.Time = edit.EndTime.ToLocalTime().TimeOfDay;
            NoteEntry.Text = edit.Note;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.Text = "";

        var start = StartDate.Date + StartTime.Time;
        var end = EndDate.Date + EndTime.Time;

        if (end <= start)
        {
            ErrorLabel.Text = "Koniec musi być później niż start.";
            return;
        }

        var dto = new TrainingSessionCreateUpdateDto
        {
            StartTime = start,
            EndTime = end,
            Note = string.IsNullOrWhiteSpace(NoteEntry.Text) ? null : NoteEntry.Text.Trim()
        };

        if (_edit is null)
        {
            var (ok, _, _) = await _api.PostAsync<TrainingSessionCreateUpdateDto, TrainingSessionReadDto>("api/training-sessions", dto);
            if (!ok) { ErrorLabel.Text = "Nie udało się dodać."; return; }
        }
        else
        {
            var (ok, _) = await _api.PutAsync($"api/training-sessions/{_edit.Id}", dto);
            if (!ok) { ErrorLabel.Text = "Nie udało się zapisać."; return; }
        }

        await _onSaved();
        await Navigation.PopAsync();
    }
}
