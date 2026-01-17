using BeFit.Mobile.Models;
using BeFit.Mobile.Services;

namespace BeFit.Mobile.Views;

public partial class ExerciseTypeEditPage : ContentPage
{
    private readonly ApiClient _api;
    private readonly ExerciseTypeReadDto? _edit;
    private readonly Func<Task> _onSaved;

    public ExerciseTypeEditPage(ApiClient api, ExerciseTypeReadDto? edit, Func<Task> onSaved)
    {
        InitializeComponent();
        _api = api;
        _edit = edit;
        _onSaved = onSaved;

        Title = edit is null ? "Dodaj typ" : "Edytuj typ";
        if (_edit is not null)
        {
            NameEntry.Text = _edit.Name;
            DescEditor.Text = _edit.Description;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.Text = "";
        var dto = new ExerciseTypeCreateUpdateDto
        {
            Name = NameEntry.Text?.Trim() ?? "",
            Description = string.IsNullOrWhiteSpace(DescEditor.Text) ? null : DescEditor.Text.Trim()
        };

        if (dto.Name.Length < 2 || dto.Name.Length > 80)
        {
            ErrorLabel.Text = "Nazwa musi mieć 2–80 znaków.";
            return;
        }
        if (dto.Description is not null && dto.Description.Length > 250)
        {
            ErrorLabel.Text = "Opis max 250 znaków.";
            return;
        }

        if (_edit is null)
        {
            var (ok, _, _) = await _api.PostAsync<ExerciseTypeCreateUpdateDto, ExerciseTypeReadDto>("api/exercise-types", dto);
            if (!ok) { ErrorLabel.Text = "Nie udało się dodać."; return; }
        }
        else
        {
            var (ok, _) = await _api.PutAsync($"api/exercise-types/{_edit.Id}", dto);
            if (!ok) { ErrorLabel.Text = "Nie udało się zapisać."; return; }
        }

        await _onSaved();
        await Navigation.PopAsync();
    }
}
