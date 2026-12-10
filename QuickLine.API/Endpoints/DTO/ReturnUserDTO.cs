namespace QuickLine.API.Endpoints.DTO;

public class ReturnUserDTO
{
    public string Email { get; private set; }
    public string Role { get; private set; }

    public ReturnUserDTO(string email, string role)
    {
        Email = email;
        Role = role;
    }
}