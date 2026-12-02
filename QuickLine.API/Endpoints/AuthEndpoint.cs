using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using QuickLine.API.AuthSettings;
using QuickLine.API.Endpoints.DTO;
using QuickLine.Application.Interfaces;
using QuickLine.Domain.Constants;

namespace QuickLine.API.Endpoints;
 

/**
 * These endpoint handles Authentication calls to the API
 */
public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthentication(this IEndpointRouteBuilder endpoints)
    {
        //Post for registering a User to the system
        endpoints.MapPost("/register/user", async (UserDTO userDto, IUserService userService) =>
        {
            //call UserService to register user
            var result = await userService.RegisterUserAsync(userDto.Email, userDto.Password);
            
            //check result of the registration
            if (!result)
            {
                return Results.BadRequest("Failed to register user");
            }
            
            return Results.Ok("Register successful");
        }).AllowAnonymous();
        
        //Post for login 
        endpoints.MapPost("/login", async (UserDTO userDto, IUserService userService, HttpContext httpContext) =>
        {
            //Check database if User exists and has valid login credentials
            var loginResult = await userService.ValidateUserAsync(userDto.Email, userDto.Password);
            
            //Check if result has failed
            if (!loginResult.Success || loginResult.User == null)
            {
                return Results.Unauthorized(); 
            }
            
            //Get user from result
            var user = loginResult.User;
            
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
            //header to the response using httpcontext 
            await httpContext.SignInAsync(AuthSchemes.Cookie, principal);
            return Results.Ok("Login successful");
        }).AllowAnonymous(); 
        
        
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