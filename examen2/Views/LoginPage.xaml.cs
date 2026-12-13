using examen2.Services;

namespace examen2.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() => InitializeComponent();

    async void OnIngresar(object? sender, EventArgs e)
    {
        var usuario = txtUsuario.Text?.Trim();
        var clave = txtClave.Text;
        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
        {
            await DisplayAlert("Aviso", "Ingrese usuario y contraseña.", "OK");
            return;
        }

        btnIngresar.IsEnabled = false;
        cargando.IsRunning = true;
        try
        {
            await ApiService.LoginAsync(usuario, clave);
            txtUsuario.Text = txtClave.Text = "";
            await Shell.Current.GoToAsync("//main/perfil");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            btnIngresar.IsEnabled = true;
            cargando.IsRunning = false;
        }
    }
}