using QuickLine.Application.Services;
using QuickLine.Domain.Constants;
using QuickLine.Infrastructure.Repositories;
using QuickLine.Infrastructure.Test_Repo;

namespace QuickLine.Test;

public class UserServiceTest
{
    private InMemoryUserRepository _testRepository = null!;
    private UserService _userService = null!;
    
    [SetUp]
    public void Setup()
    {
        _testRepository = new InMemoryUserRepository();
        _userService = new UserService(_testRepository);
    }

    [Test]
    public async Task RegisterUserAsync_WhenUserNotInDB_ReturnsTrueSetsCorrectParams()
    {
        // Arrange
        var email = "newEmail@mail.com";
        var password = "newPassword";
        var role = Roles.User;
        
        // Act
        var regResult =  await _userService.RegisterUserAsync(email, password, role);
        var readResult = await _testRepository.ReadUserByEmailAsync(email);
        
        
        // Assert
        Assert.That(regResult, Is.True);
        Assert.That(readResult, Is.Not.Null.Or.Empty);
        Assert.That(readResult.Email, Is.EqualTo(email));
        Assert.That(readResult.Password, Is.EqualTo(password));
        Assert.That(readResult.Role, Is.EqualTo(role));
    }
    
    [Test]
    public async Task RegisterUserAsync_WhenUserInDB_ReturnsFalse()
    {
        // Arrange 
        var email = "newEmail@mail.com";
        var password = "newPassword";
        var role = Roles.User;
        await _userService.RegisterUserAsync(email, password, role);
        
        var email2 = "newEmail@mail.com";
        var password2 = "Supps";
        var role2 = Roles.Admin;
        
        // Act
        var result =  await _userService.RegisterUserAsync(email2, password2, role2);
        
        // Assert
        Assert.That(result, Is.False);
    }
    
    [Test]
    public async Task RegisterUserAsync_WithInvalidEmail_ThrowsArgumentException()
    {
        // Arrange
        var email = "BadMail.com";
        var password = "newPassword";
        var role = Roles.User;
        
        // Act
        // Assert
        Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _userService.RegisterUserAsync(email, password, role);
        });
    }
    
}