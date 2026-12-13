using examen2.Models;
using examen2.Services;

namespace examen2.Views;

public partial class ListadoPage : ContentPage
{
    public ListadoPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            lista.ItemsSource = await ApiService.ObtenerUsuariosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    async void OnSeleccion(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Usuario u) return;
        lista.SelectedItem = null;
        await Shell.Current.GoToAsync("detalle",
            new Dictionary<string, object> { ["usuario"] = u });
    }
}