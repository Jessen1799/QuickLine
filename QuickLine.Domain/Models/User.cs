using System.Text.RegularExpressions;
using QuickLine.Domain.Constants;

namespace QuickLine.Domain.Models;


/// <summary>
/// A user Domain class that validates Emails via Regex
/// To construct User Class, use the supplied factory
/// </summary>
public class User
{
    //Simple email regex that validates that there is none whitespace in-front of, and after @ and .
    //[^\s@] = none-whitespace and not @ 
    private static readonly string EmailRegex = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
    
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string Role { get; private set; }
    
    
    
    /// <summary>
    /// Private Method for creating Users
    /// Used by the inner factory
    /// </summary>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <param name="role"></param>
    /// <exception cref="ArgumentException"></exception>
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

    /// <summary>
    /// Method for validating the supplied email with regex
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    private static bool IsValidEmail(string email)
    {
        //Check if email given is a match to regex pattern
       return Regex.IsMatch(email, EmailRegex);
    }
    
    
    /// <summary>
    /// Inner Factory class for constructing user objects with different roles 
    /// </summary>
    public static class Factory
    {
        public static User CreateUser(string email, string password)
            => new User(email, password, Roles.User);

        public static User CreateAdmin(string email, string password)
            => new User(email, password, Roles.Admin);

    }
    
}