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
        return await _userRepository.CreateUserAsync(newUser);;
    }
    

    // a method for validating a User from the database
    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        
        /*
        //Check user exist in the databae
        var existingUser = await _userRepository.ReadUserByEmailAsync(email);
        
        //return null if User not in the database
        //Validate user password
        //return null if password does not match
        if (existingUser == null || existingUser.Password != password)
        {
            return null;
        }
        */

        User testUser = User.Factory.CreateAdmin("mikkel@live.dk", "1234"); 
        //return User if password matches
        return testUser;
    }

    //a method for getting all registered users from database
    public Task<List<User>> GetAllUsersAsync()
    {
        return  _userRepository.GetAllUsersAsync();
    }
}