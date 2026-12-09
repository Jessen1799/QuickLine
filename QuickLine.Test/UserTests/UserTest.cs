using QuickLine.Domain.Constants;
using QuickLine.Domain.Models;

namespace QuickLine.Test.UserTests;

public class UserTest
{
    
    [TestCase("user@mail.com", "user@mail.com")]
    [TestCase("user+tag@mail.com", "user+tag@mail.com")]
    [TestCase("user@sub.mail.com", "user@sub.mail.com")]
    [TestCase("USER@MAIL.COM", "user@mail.com")]
    [TestCase("user123@mail.dk", "user123@mail.dk")]
    public void CreateUser_WithValidMail_SetsCorrectProperties(string email, string expectedEmail)
    {
        // Arrange
        var password = "newPassword";
        var targetRole = Roles.User;
        
        // Act
        var testUser = User.Factory.CreateUser(email, password);
        
        // Assert
        Assert.That(testUser, Is.Not.Null);
        Assert.That(testUser.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(testUser.Email, Is.EqualTo(expectedEmail));
        Assert.That(testUser.Password, Is.EqualTo(password));
        Assert.That(testUser.Role, Is.EqualTo(targetRole));
    }
    
    
    [TestCase("admin@mail.com", "admin@mail.com")]
    [TestCase("admin.name@mail.com", "admin.name@mail.com")]
    [TestCase("admin+tag@mail.com", "admin+tag@mail.com")]
    [TestCase("admin@sub.mail.com", "admin@sub.mail.com")]
    [TestCase("ADMIN@MAIL.COM", "admin@mail.com")]
    [TestCase("admin123@mail.dk", "admin123@mail.dk")]
    public void CreateAdmin_WithValidMail_SetsCorrectProperties(string email, string expectedEmail)
    {
        // Arrange
        var password = "newPassword";
        var targetRole = Roles.Admin;
        
        // Act
        var testUser = User.Factory.CreateAdmin(email, password);
        
        // Assert
        Assert.That(testUser, Is.Not.Null);
        Assert.That(testUser.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(testUser.Email, Is.EqualTo(expectedEmail));
        Assert.That(testUser.Password, Is.EqualTo(password));
        Assert.That(testUser.Role, Is.EqualTo(targetRole));
    }
    
    
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("user  @mail.com")]
    [TestCase("usermail.com")]
    [TestCase("user@mail")]
    [TestCase("@mail.com")]
    [TestCase("user@")]
    [TestCase("user@@mail.com")]
    [TestCase("user@mail.")]
    public void CreateUser_WithInvalidMail_ThrowsArgumentException(string? email)
    {
        // Arrange
        var password = "newPassword";
        
        // Act
        // Assert
        Assert.Throws<ArgumentException>( () => User.Factory.CreateUser(email!, password));
    }
    
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("admin  @mail.com")]
    [TestCase("adminmail.com")]
    [TestCase("admin@mail")]
    [TestCase("@mail.com")]
    [TestCase("admin@")]
    [TestCase("admin@@mail.com")]
    [TestCase("admin@mail.")]
    public void CreateAdmin_WithInvalidMail_ThrowsArgumentException(string? email)
    { 
        // Arrange
        var password = "newPassword";
        
        // Act
        // Assert
        Assert.Throws<ArgumentException>( () => User.Factory.CreateAdmin(email!, password));
    }
    
    
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void CreateUser_WithInvalidPassword_ThrowsArgumentException(
        string? password)
    {
        // Arrange
        var email = "user@mail.com";

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => User.Factory.CreateUser(email, password!));
    }
    
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void CreateAdmin_WithInvalidPassword_ThrowsArgumentException(string? password)
    {
        // Arrange
        var email = "admin@mail.com";

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => User.Factory.CreateAdmin(email, password!));
    }
    
    [Test]
    public void CreateUser_WithUppercaseEmail_NormalizesEmail()
    {
        // Arrange
        var email = "USER@MAIL.COM";
        var password = "newPassword";

        // Act
        var user = User.Factory.CreateUser(email, password);

        // Assert
        Assert.That(user.Email, Is.EqualTo("user@mail.com"));
    }
    
    [Test]
    public void CreateUser_WhenCreatingTwoUsers_GeneratesDifferentIds()
    {
        // Arrange
        var email = "user@mail.com";
        var password = "newPassword";

        // Act
        var user1 = User.Factory.CreateUser(email, password);
        var user2 = User.Factory.CreateUser(email, password);

        // Assert
        Assert.That(user1.Id, Is.Not.EqualTo(user2.Id));
    }
    
}