using QuickLine.Domain.Constants;

namespace QuickLine.Domain.Models;

public class User
{
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string Role { get; private set; }
    
    //Make user private so that they call factory
    private User(string email, string password, string role)
    {
        Email = email;
        Password = password;
        Role = role;
    }

    public static class Factory
    {
        public static User CreateUser(string email, string password)
            => new User(email, password, Roles.User);

        public static User CreateAdmin(string email, string password)
            => new User(email, password, Roles.User);

    }
}