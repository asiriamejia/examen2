
namespace examen2.Models;
public class Usuario{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Image { get; set; } = "";
    public string Username { get; set; } = "";
    public int Age { get; set; }
    public string NombreCompleto => $"{FirstName} {LastName}";
}

public class LoginResponse { public string AccessToken { get; set; } = ""; }

public class UsuariosResponse { public List<Usuario> Users { get; set; } =      new(); }
