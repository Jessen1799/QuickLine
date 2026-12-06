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
    
    //A method for storing a new User to the database
    public async Task<bool> RegisterUserAsync(string email, string password)
    {
        //check if user already exists based on email.
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        
        //Validate result
        //if exist, throw false
        if (existingUser != null)
        {
            return false;
        }
        
        //Create User object with user role
        var user = User.Factory.CreateUser(email, password);
        
        //Save user to database
        var  result = await _userRepository.CreateUserAsync(user);
        //Check result 
        return result;
    }


    //A method for storing a new Admin to the database
    public async Task<bool> RegisterAdminAsync(string email, string password)
    {
        //check if admin already exists based on email.
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        
        //Validate result
        //if exist, throw false
        if (existingUser != null)
        {
            return false;
        }
        
        //Create User object with admin role
        var user = User.Factory.CreateAdmin(email, password);
        
        //Save Admin to database
        var  result = await _userRepository.CreateUserAsync(user);
        //Check result 
        return result;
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