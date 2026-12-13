using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using QuickLine.API.AuthSettings;
using QuickLine.API.Endpoints.DTO;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Constants;

namespace QuickLine.API.Endpoints;


/// <summary>
/// A class holding an IEndpointRouteBuilder extension method for API calls that
/// interact with the User Domain class.
/// </summary>
public static class UserEndpoint
{
    /// <summary>
    /// A static method with user authentication and registration endpoints.
    /// </summary>
    /// <param name="endpoints"></param>
    /// <returns></returns>
    public static IEndpointRouteBuilder MapAuthentication(this IEndpointRouteBuilder endpoints)
    {
        //Post for registering a User to the system
        endpoints.MapPost("/register/user", async (UserDTO userDto, IUserService userService) =>
        {
            try
            {
                //call UserService to register user
                var result = await userService.RegisterUserAsync(userDto.Email, userDto.Password, Roles.User);
            
                //check result of the registration
                if (!result)
                {
                    return Results.BadRequest("Failed to register user");
                }
            
                return Results.Ok("Register successful");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex);
                return Results.BadRequest(ex.Message);
            }
            
        }).AllowAnonymous();
        
        
        //Post for registering an Admin to the system
        endpoints.MapPost("/register/admin", async (UserDTO userDto, IUserService userService) =>
        {
            try
            {
                //call UserService to register user
                var result = await userService.RegisterUserAsync(userDto.Email, userDto.Password, Roles.Admin);
            
                //check result of the registration
                if (!result)
                {
                    return Results.BadRequest("Failed to register user");
                }
            
                return Results.Ok("Register successful");
            }
            catch (ArgumentException ex)
            {
                //Catch bubble up exception from User
                Console.WriteLine(ex);
                return Results.BadRequest(ex.Message);
            }
            
           
        }).RequireAuthorization(AuthPolicy.AdminOnly);
        
        //Get for getting all Users and Admins from the database
        endpoints.MapGet("/users", async (IUserService userService ) =>
        {
            //Get user from database
            var users = await userService.GetAllUsersAsync();

            //Convert to Dto
            var returnUserDtos = users.Select(user => new ReturnUserDTO(user.Email, user.Role));
            
            //return Dtos
            return Results.Ok(returnUserDtos);

        }).RequireAuthorization(AuthPolicy.AdminOnly); 
        
        
        
        //Post for login 
        endpoints.MapPost("/login", async (UserDTO userDto, IUserService userService, HttpContext httpContext) =>
        {
            //Check database if User exists and has valid login credentials
            var user = await userService.ValidateUserAsync(userDto.Email, userDto.Password);
            
            //Check if result has failed
            if (user== null)
            {
                return Results.Unauthorized(); 
            }
            
            //create claims with Users Role
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, user.Role),
            };
            
            //Create ClaimsIdentity with claims and using our cookie scheme
            var identity = new ClaimsIdentity(claims, AuthSchemes.Cookie);
            
            //Create ClaimsPrincipal with ClaimsIdentity
            var principal = new ClaimsPrincipal(identity);
            
            //Pack in our principal in Cookie with cookie scheme selected and write the Set-cookie
            //header to the response using httpContext 
            await httpContext.SignInAsync(AuthSchemes.Cookie, principal);
            return Results.Ok("Login successful");
            
        }).AllowAnonymous(); 
        
        //Get for verifying admin
        endpoints.MapGet("/verify/admin", () => Results.Ok()).RequireAuthorization(AuthPolicy.AdminOnly);
        
        //Post for logout
        endpoints.MapPost("/logout", async (HttpContext httpContext) =>
        {
            //Write the Set-Cookie header to delete the cookie from client
            await httpContext.SignOutAsync(AuthSchemes.Cookie);
            
            return Results.Ok("Logout successful");
        }).RequireAuthorization();
        
        return endpoints;
    }
    
}