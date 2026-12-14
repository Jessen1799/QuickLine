using QuickLine.Application.Interfaces;
using QuickLine.Domain.Constants;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;


/// <summary>
/// A Class for coordinating, storing and controlling business logic around the User domain object
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
        
    }
    
    /// <summary>
    /// A method for storing a User to the database using UserRepository.
    /// The supplied role is used to create different type of User
    /// </summary>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <param name="role"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public async Task<bool> RegisterUserAsync(string email, string password, string role)
    {
        
        //check if user already exists based on email.
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        
        //Validate result
        if (existingUser != null)
        {
            return false;
        }

        //Create User object with user role using factory
        User newUser;
        switch (role)
        {
            case Roles.User:
                newUser = User.Factory.CreateUser(email, password);
                break;
            case Roles.Admin:
                newUser = User.Factory.CreateAdmin(email, password);
                break;
            default:
                throw new ArgumentException("Unknown role");
        }
        
        //Save user to database
        return await _userRepository.CreateUserAsync(newUser);;
    }
    

  
    /// <summary>
    /// A method for validating a User from the database using UserRepository.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        //Check user exist in the database
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        
        //return null if User not in the database
        //Validate user password
        //return null if password does not match
        if (existingUser == null || existingUser.Password != password)
        {
            return null;
        }
        
        //return User if password matches
        return existingUser;
    }

    
    /// <summary>
    /// a method for getting all registered users from database using UserRepository
    /// </summary>
    /// <returns></returns>
    public Task<List<User>> GetAllUsersAsync()
    {
        return  _userRepository.GetAllUsersAsync();
    }
}