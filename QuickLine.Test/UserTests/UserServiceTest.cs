using QuickLine.Application.Services;
using QuickLine.Domain.Constants;
using QuickLine.Domain.Models;
using QuickLine.Infrastructure.Test_Repo;

namespace QuickLine.Test.UserTests;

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

    
    [TestCase(Roles.Admin)]
    [TestCase(Roles.User)]
    public async Task RegisterUserAsync_WhenUserNotInDB_ReturnsTrueAndStoresUser(string role)
    {
        // Arrange
        var email = "newEmail@mail.com";
        var password = "newPassword";
        
        // Act
        var regResult =  await _userService.RegisterUserAsync(email, password, role);
        var readResult = await _testRepository.ReadUserByEmailAsync(email);
        
        
        // Assert
        Assert.That(regResult, Is.True);
        Assert.That(readResult, Is.Not.Null);
        Assert.That(readResult!.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(readResult.Email, Is.EqualTo(email.ToLowerInvariant()));
        Assert.That(readResult.Password, Is.EqualTo(password));
        Assert.That(readResult.Role, Is.EqualTo(role));
    }
    
    [Test]
    public async Task RegisterUserAsync_WhenUserInDB_ReturnsFalse()
    {
        // Arrange 
        var email = "newEmail@mail.com";
        var password = "originalpassword";
        var user = User.Factory.CreateUser(email, password);
        await _testRepository.CreateUserAsync(user);
        
        
        // Act
        var result =  await _userService.RegisterUserAsync(email, "changedpassword", Roles.Admin);
        
        // Assert
        var users = await _testRepository.GetAllUsersAsync();
        var existingUser = await _testRepository.ReadUserByEmailAsync(email);
        
        Assert.That(result, Is.False);
        Assert.That(users, Has.Count.EqualTo(1));
        Assert.That(existingUser!.Id, Is.EqualTo(user.Id));
        Assert.That(existingUser, Is.Not.Null);
        Assert.That(existingUser.Password, Is.EqualTo(password));
        Assert.That(existingUser.Role, Is.EqualTo(Roles.User));
    }
    
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("BadMail.com")]
    public void RegisterUserAsync_WithInvalidEmail_ThrowsArgumentException(string? email)
    {
        // Arrange
        var password = "newPassword";
        var role = Roles.User;
        
        // Act
        // Assert
        Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _userService.RegisterUserAsync(email!, password, role);
        });
    }
    
    [TestCase("Unknown")]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase(null)]
    public void RegisterUserAsync_WithInvalidRole_ThrowsArgumentException(string? role)
    {
        // Arrange
        var email = "user@mail.com";
        var password = "newPassword";

        // Act & Assert
        Assert.ThrowsAsync<ArgumentException>(() => _userService.RegisterUserAsync(email, password, role!));
    }
    
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void RegisterUserAsync_WithInvalidPassword_ThrowsArgumentException(string? password)
    {
        // Arrange
        var email = "user@mail.com";

        // Act & Assert
        Assert.ThrowsAsync<ArgumentException>(() => _userService.RegisterUserAsync(email, password!, Roles.User));
    }
    
    [Test]
    public async Task ValidateUserAsync_WithCorrectCredentials_ReturnsUser()
    {
        // Arrange
        var email = "user@mail.com";
        var password = "newPassword";

        var user = User.Factory.CreateUser(email, password); 
        await _testRepository.CreateUserAsync(user);

        // Act
        var result = await _userService.ValidateUserAsync(email, password);

        // Assert
        Assert.That(result, Is.SameAs(user));
    }
    
    [Test]
    public async Task ValidateUserAsync_WithIncorrectPassword_ReturnsNull()
    {
        // Arrange
        var email = "user@mail.com";
        var user = User.Factory.CreateUser(email, "correctPassword");

        await _testRepository.CreateUserAsync(user);

        // Act
        var result = await _userService.ValidateUserAsync(
            email, "wrongPassword");

        // Assert
        Assert.That(result, Is.Null);
    }
    
    [Test]
    public async Task ValidateUserAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        // Arrange
        var email = "unknown@mail.com";
        var password = "newPassword";

        // Act
        var result = await _userService.ValidateUserAsync(email, password);

        // Assert
        Assert.That(result, Is.Null);
    }
    
    [Test]
    public async Task GetAllUsersAsync_WhenRepositoryIsEmpty_ReturnsEmptyList()
    {
        // Act
        var result = await _userService.GetAllUsersAsync();

        // Assert
        Assert.That(result, Is.Empty);
    }
    
    [Test]
    public async Task GetAllUsersAsync_WhenUsersExist_ReturnsAllUsers()
    {
        // Arrange
        var user = User.Factory.CreateUser( "user@mail.com", "password");
        var admin = User.Factory.CreateAdmin( "admin@mail.com", "password");

        await _testRepository.CreateUserAsync(user);
        await _testRepository.CreateUserAsync(admin);

        // Act
        var result = await _userService.GetAllUsersAsync();

        // Assert
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result, Is.EquivalentTo([user, admin]));
    }
}