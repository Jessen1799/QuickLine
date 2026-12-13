namespace QuickLine.AdminFrontend.Services.ServiceDTO;

/// <summary>
/// DTO used to transmit credentials via Json 
/// </summary>
public class LoginDTO
{
    public string Email { get; set; }
    public string Password { get; set; }

    public LoginDTO(string email, string password)
    {
        Email = email;
        Password = password;
    }
}