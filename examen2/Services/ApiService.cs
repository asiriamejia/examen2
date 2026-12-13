using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using examen2.Models;

namespace examen2.Services;

public static class ApiService
{
    const string ClaveToken = "accessToken";

    static readonly HttpClient http = new()
    {
        BaseAddress = new Uri("https://dummyjson.com/"),
        Timeout = TimeSpan.FromSeconds(20)
    };

    public static async Task LoginAsync(string usuario, string clave)
    {
        var peticion = new HttpRequestMessage(HttpMethod.Post, "auth/login")
        {
            Content = JsonContent.Create(new { username = usuario, password = clave })
        };
        var datos = await EnviarAsync<LoginResponse>(peticion, true);
        await SecureStorage.Default.SetAsync(ClaveToken, datos.AccessToken);
    }

    public static async Task<Usuario> ObtenerPerfilAsync()
    {
        var token = await SecureStorage.Default.GetAsync(ClaveToken);
        var peticion = new HttpRequestMessage(HttpMethod.Get, "auth/me");
        peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await EnviarAsync<Usuario>(peticion);
    }

    public static async Task<List<Usuario>> ObtenerUsuariosAsync()
    {
        var peticion = new HttpRequestMessage(HttpMethod.Get, "users?limit=30");
        return (await EnviarAsync<UsuariosResponse>(peticion)).Users;
    }

    public static void CerrarSesion() => SecureStorage.Default.Remove(ClaveToken);

    static async Task<T> EnviarAsync<T>(HttpRequestMessage peticion, bool esLogin = false)
    {
        // primero reviso que haya internet
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            throw new Exception("No hay conexión a internet. Revise su red.");

        try
        {
            using var respuesta = await http.SendAsync(peticion);

            if (esLogin && (respuesta.StatusCode == HttpStatusCode.BadRequest ||
                            respuesta.StatusCode == HttpStatusCode.Unauthorized))
                throw new Exception("Usuario o contraseña incorrectos.");

            if (!respuesta.IsSuccessStatusCode)
                throw new Exception($"Error del servidor ({(int)respuesta.StatusCode}).");

            return await respuesta.Content.ReadFromJsonAsync<T>()
                   ?? throw new Exception("El servidor respondió sin datos.");
        }
        catch (HttpRequestException)
        {
            throw new Exception("No se pudo comunicar con el servidor.");
        }
        catch (TaskCanceledException)
        {
            throw new Exception("El servidor tardó demasiado en responder.");
        }
        catch (JsonException)
        {
            throw new Exception("La respuesta del servidor no es válida.");
        }
    }
}