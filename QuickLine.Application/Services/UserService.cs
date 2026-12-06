using QuickLine.Application.Interfaces;
using QuickLine.Domain.Constants;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

/**
 * A Class for coordination, storing and controlling business logic around the User domain object
 */
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
    //A method for storing a new User/Admin to the database
    public async Task<bool> RegisterUserAsync(string email, string password, string role)
    {
        //check if user already exists based on email.
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        
        //Validate result
        //if user exist, return false
        if (existingUser != null)
        {
            return false;
        }

        //Create User object with user rol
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
        await _userRepository.CreateUserAsync(newUser);
        //return true 
        return true;
    }
    

    // a method for validating a User from the database
    public async Task<(User? User, bool Success)> ValidateUserAsync(string email, string password)
    {
        //Check user exist in the databae
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        //return null and false and if User not in the database
        if (existingUser == null)
        {
            return (null, false);
        }
        //Validate user password
        //return null and false and if User not in the database
        if (password != existingUser.Password)
        {
            return (null, false);
        }
        //return User and true if password matches
        return (existingUser, true);
    }

    //a method for getting all registered users from database
    public Task<List<User>> GetAllUsersAsync()
    {
        return  _userRepository.GetAllUsersAsync();
    }
}