namespace QuickLine.Domain.Models;

public class User
{
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string Role { get; private set; }

    public User(string email, string password, string role)
    {
        Email = email;
        Password = password;
        Role = role;
    }
}