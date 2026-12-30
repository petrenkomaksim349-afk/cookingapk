using cookingapk.Models;
using cookingapk.Services;

namespace cookingapk;

public partial class MainPage : ContentPage
{
    private readonly Services.recipes _service = new();

    public MainPage()
    {
        InitializeComponent();
        Search.Placeholder = Strings.SearchPlaceholder;
        Title = Strings.AppTitle;
        Loaded += async (_, _) => await LoadAsync("chicken");
    }

    private async void OnSearch(object? sender, EventArgs e)
    {
        var q = Search.Text?.Trim();
        if (!string.IsNullOrEmpty(q)) await LoadAsync(q);
    }

    private async Task LoadAsync(string query)
    {
        Busy.IsRunning = true;
        try
        {
            var found = await _service.SearchAsync(query);
            List.ItemsSource = found;
            if (found.Count == 0)
                await DisplayAlert(Strings.AppTitle, Strings.NothingFound, Strings.Ok);
        }
        catch
        {
            await DisplayAlert(Strings.Error, Strings.NoInternet, Strings.Ok);
        }
        finally
        {
            Busy.IsRunning = false;
        }
    }

    private async void OnSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Models.recipes r)
        {
            List.SelectedItem = null;
            await Navigation.PushAsync(new DetailPage(r));
        }
    }
}
