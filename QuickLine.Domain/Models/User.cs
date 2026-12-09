using System.Text.RegularExpressions;
using QuickLine.Domain.Constants;

namespace QuickLine.Domain.Models;

public class User
{
    private static readonly string EmailRegex = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
    
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string Role { get; private set; }
    
    
    //Make user private so that they call factory
    private User(string email, string password, string role)
    {
        //Check if email is null, whitespace or invalid
        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            throw new ArgumentException($"Invalid email address: {email}");
        
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Invalid password format");

        Id = Guid.NewGuid();
        Email = email.ToLowerInvariant();
        Password = password;
        Role = role;
    }

    private static bool IsValidEmail(string email)
    {
        //Check if email given is a match to regex pattern
       return Regex.IsMatch(email, EmailRegex);
    }
    
    
    public static class Factory
    {
        public static User CreateUser(string email, string password)
            => new User(email, password, Roles.User);

        public static User CreateAdmin(string email, string password)
            => new User(email, password, Roles.Admin);

    }
    
}