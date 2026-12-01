namespace QuickLine.Domain.Models;

public class User
{
    private string Email { get; set; }
    private string Password { get; set; }
    private string Role {get; set;}
    
    public User(string email, string password, string role)
    {
        Email = email;
        Password = password;
        Role = role;
    }
    
}