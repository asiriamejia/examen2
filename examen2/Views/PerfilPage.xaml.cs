using examen2.Services;

namespace examen2.Views;

public partial class PerfilPage : ContentPage
{
    bool cargado;

    public PerfilPage() => InitializeComponent();

    // Carga foto, nombre y correo desde /auth/me
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (cargado) return;
        try
        {
            var u = await ApiService.ObtenerPerfilAsync();
            imgPerfil.Source = u.Image;
            lblNombre.Text = u.NombreCompleto;
            lblCorreo.Text = u.Email;
            cargado = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // Tomar foto y guardarla en la galería
    async void OnTomarFoto(object? sender, EventArgs e)
    {
        try
        {
            if (await Permissions.RequestAsync<Permissions.Camera>() != PermissionStatus.Granted)
            {
                await DisplayAlert("Permiso denegado", "No se puede usar la cámara sin permiso.", "OK");
                return;
            }

            var foto = await MediaPicker.Default.CapturePhotoAsync();
            if (foto == null) return;

            var ruta = await MostrarFoto(foto);
            await GuardarEnGaleria(ruta);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Problema con la foto: {ex.Message}", "OK");
        }
    }

    // Elegir foto de la galería
    async void OnGaleria(object? sender, EventArgs e)
    {
        try
        {
            var foto = await MediaPicker.Default.PickPhotoAsync();
            if (foto != null) await MostrarFoto(foto);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo abrir la galería: {ex.Message}", "OK");
        }
    }

    async Task<string> MostrarFoto(FileResult foto)
    {
        var ruta = Path.Combine(FileSystem.CacheDirectory, $"{Guid.NewGuid()}.jpg");
        using (var origen = await foto.OpenReadAsync())
        using (var destino = File.Create(ruta))
            await origen.CopyToAsync(destino);

        imgFoto.Source = ImageSource.FromFile(ruta);
        return ruta;
    }

    async Task GuardarEnGaleria(string ruta)
    {
#if ANDROID
        // Solo Android 9 o anterior necesita permiso para guardar
        if (!OperatingSystem.IsAndroidVersionAtLeast(29) &&
            await Permissions.RequestAsync<Permissions.StorageWrite>() != PermissionStatus.Granted)
        {
            await DisplayAlert("Permiso denegado", "La foto no se guardó en la galería.", "OK");
            return;
        }

        var valores = new Android.Content.ContentValues();
        valores.Put(Android.Provider.MediaStore.IMediaColumns.DisplayName,
                    $"examen2_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");
        valores.Put(Android.Provider.MediaStore.IMediaColumns.MimeType, "image/jpeg");

        var resolver = Android.App.Application.Context.ContentResolver!;
        var uri = resolver.Insert(
            Android.Provider.MediaStore.Images.Media.ExternalContentUri!, valores)!;

        using (var entrada = File.OpenRead(ruta))
        using (var salida = resolver.OpenOutputStream(uri)!)
            await entrada.CopyToAsync(salida);

        await DisplayAlert("Listo", "Foto guardada en la galería.", "OK");
#endif
    }

    // Obtener latitud y longitud
    async void OnUbicacion(object? sender, EventArgs e)
    {
        try
        {
            var estado = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (estado != PermissionStatus.Granted)
            {
                await DisplayAlert("Permiso denegado", "Sin permiso no se puede obtener la ubicación.", "OK");
                return;
            }

            var peticion = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
            var pos = await Geolocation.Default.GetLocationAsync(peticion);
            lblUbicacion.Text = pos == null
                ? "No se pudo obtener la ubicación."
                : $"Latitud: {pos.Latitude:F6}\nLongitud: {pos.Longitude:F6}";
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlert("GPS apagado", "Active la ubicación del dispositivo.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo obtener la ubicación: {ex.Message}", "OK");
        }
    }

    // Cerrar sesión: borra el token
    async void OnCerrarSesion(object? sender, EventArgs e)
    {
        ApiService.CerrarSesion();
        cargado = false;
        imgPerfil.Source = null;
        imgFoto.Source = null;
        lblNombre.Text = lblCorreo.Text = lblUbicacion.Text = "";
        await Shell.Current.GoToAsync("//login");
    }
}